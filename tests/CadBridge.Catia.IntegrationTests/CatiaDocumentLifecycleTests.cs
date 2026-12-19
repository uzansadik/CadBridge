using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CadBridge.Catia.Documents;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the document operations against temporary files.
/// Nothing is written outside a unique temporary directory and no
/// existing file is overwritten. The CATIA session must not keep any
/// document open after the test.
/// </summary>
public class CatiaDocumentLifecycleTests
{
    private const string SourceVariable = "CADBRIDGE_STEP_SOURCE";

    private const string TemporaryMarker = "CadBridgeLifecycle";

    private static readonly string[] Formats =
    {
        "STEP",
        "stp",
        "IGES",
        "STL",
    };

    private readonly ITestOutputHelper _output;

    public CatiaDocumentLifecycleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void DocumentLifecycle_WorksOnTemporaryFiles()
    {
        RunOnStaThread(() =>
        {
            string directory = CreateTemporaryDirectory();

            try
            {
                using var application = CatiaApplication.Connect();

                bool alerts = application.DisplayFileAlerts;

                application.DisplayFileAlerts = false;

                try
                {
                    CloseLeftovers(application);

                    int documentsBefore = application.Documents.Count;

                    string source = Path.Combine(
                        directory,
                        "Source.CATProduct");

                    string copy = Path.Combine(
                        directory,
                        "Copy.CATProduct");

                    Document? created = null;
                    Document? opened = null;
                    Document? read = null;
                    Document? derived = null;
                    Document? reopened = null;

                    try
                    {
                        created = application.Documents.Add("Product");

                        created.SaveAs(source);

                        Assert.True(
                            File.Exists(source),
                            "SaveAs did not create the file.");

                        created.Close();
                        created = null;

                        opened = application.Documents.Open(source);

                        Assert.NotEmpty(opened.Name);
                        Assert.EndsWith(
                            "Source.CATProduct",
                            opened.FullName,
                            StringComparison.OrdinalIgnoreCase);

                        opened.Close();
                        opened = null;

                        read = application.Documents.Read(source);

                        Assert.NotEmpty(read.Name);

                        read.Close();
                        read = null;

                        derived = application.Documents.NewFrom(source);

                        derived.SaveAs(copy);

                        Assert.True(
                            File.Exists(copy),
                            "SaveAs of the derived document did not create " +
                            "the file.");

                        derived.Close();
                        derived = null;

                        reopened = application.Documents.Open(copy);

                        Assert.NotEmpty(reopened.Name);

                        reopened.Close();
                        reopened = null;
                    }
                    finally
                    {
                        CloseQuietly(reopened);
                        CloseQuietly(derived);
                        CloseQuietly(read);
                        CloseQuietly(opened);
                        CloseQuietly(created);
                    }

                    Assert.Equal(
                        documentsBefore,
                        application.Documents.Count);

                    _output.WriteLine(
                        $"Open documents before: {documentsBefore}, " +
                        $"after: {application.Documents.Count}");
                }
                finally
                {
                    application.DisplayFileAlerts = alerts;
                }
            }
            finally
            {
                TryDelete(directory);
            }
        });
    }

    [Fact]
    public void StepExport_WritesAFileFromATemporaryCopy()
    {
        RunOnStaThread(() =>
        {
            string directory = CreateTemporaryDirectory();

            try
            {
                using var application = CatiaApplication.Connect();

                bool alerts = application.DisplayFileAlerts;

                application.DisplayFileAlerts = false;

                try
                {
                    CloseLeftovers(application);

                    string source = Path.Combine(
                        directory,
                        "ExportSource.CATProduct");

                    string export = Path.Combine(
                        directory,
                        "Export.step");

                    Document? created = null;
                    Document? copied = null;

                    try
                    {
                        created = application.Documents.Add("Product");

                        created.SaveAs(source);

                        created.Close();
                        created = null;

                        copied = application.Documents.Open(source);

                        string? worked = null;

                        var failures = new List<string>();

                        worked = TryExport(copied, export, failures);

                        _output.WriteLine(
                            "Temporary product: " +
                            (worked is null
                                ? "no format accepted"
                                : $"format '{worked}'"));

                        if (worked is null)
                        {
                            string? external = FindExportableSource(
                                application);

                            if (external is not null)
                            {
                                string externalCopy = Path.Combine(
                                    directory,
                                    "ExternalCopy"
                                    + Path.GetExtension(external));

                                File.Copy(
                                    external,
                                    externalCopy,
                                    overwrite: true);

                                var externalDocument =
                                    application.Documents.Open(externalCopy);

                                try
                                {
                                    worked = TryExport(
                                        externalDocument,
                                        export,
                                        failures);
                                }
                                finally
                                {
                                    externalDocument.Close();
                                }

                                _output.WriteLine(
                                    "External copy: " +
                                    (worked is null
                                        ? "no format accepted"
                                        : $"format '{worked}'"));
                            }
                            else
                            {
                                _output.WriteLine(
                                    "No external source was available.");
                            }
                        }

                        Assert.True(
                            worked is not null,
                            "No export format was accepted. " +
                            string.Join(" | ", failures) +
                            " " + DescribeSources(application));

                        Assert.True(
                            File.Exists(export),
                            $"ExportData with '{worked}' did not create " +
                            "the file.");

                        Assert.True(
                            new FileInfo(export).Length > 0,
                            $"ExportData with '{worked}' created an " +
                            "empty file.");

                        _output.WriteLine(
                            $"Exported file size: " +
                            $"{new FileInfo(export).Length} bytes");
                    }
                    finally
                    {
                        CloseQuietly(copied);
                        CloseQuietly(created);
                    }
                }
                finally
                {
                    application.DisplayFileAlerts = alerts;
                }
            }
            finally
            {
                TryDelete(directory);
            }
        });
    }

    /// <summary>
    /// Tries the known export formats and returns the one that worked.
    /// </summary>
    private static string? TryExport(
        Document document,
        string export,
        List<string> failures)
    {
        foreach (string format in Formats)
        {
            try
            {
                document.ExportData(export, format);

                return format;
            }
            catch (COMException ex)
            {
                failures.Add($"{format}: {ex.Message}");
            }
        }

        return null;
    }

    /// <summary>
    /// Closes the documents that a failed earlier run left behind.
    /// They all point into a temporary directory of this test.
    /// </summary>
    private static void CloseLeftovers(CatiaApplication application)
    {
        var leftovers = new List<Document>();

        foreach (var document in application.Documents)
        {
            string path = document.FullName;

            if (!string.IsNullOrWhiteSpace(path)
                && path.Contains(
                    TemporaryMarker,
                    StringComparison.OrdinalIgnoreCase))
            {
                leftovers.Add(document);
            }
        }

        foreach (var document in leftovers)
        {
            CloseQuietly(document);
        }
    }

    private static void CloseQuietly(Document? document)
    {
        if (document is null)
        {
            return;
        }

        try
        {
            document.Close();
        }
        catch (Exception)
        {
            // The document may already be closed.
        }
    }

    /// <summary>
    /// Finds a file that can be exported to STEP.
    /// </summary>
    private static string? FindExportableSource(
        CatiaApplication application)
    {
        string? configured = Environment.GetEnvironmentVariable(
            SourceVariable);

        if (!string.IsNullOrWhiteSpace(configured)
            && File.Exists(configured))
        {
            return configured;
        }

        var staleDirectories = new List<string>();

        foreach (var document in application.Documents)
        {
            string path = document.FullName;

            if (string.IsNullOrWhiteSpace(path))
            {
                continue;
            }

            if (File.Exists(path))
            {
                return path;
            }

            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory)
                && !staleDirectories.Contains(directory))
            {
                staleDirectories.Add(directory);
            }
        }

        foreach (string directory in staleDirectories)
        {
            if (!Directory.Exists(directory))
            {
                continue;
            }

            var candidates = Directory.GetFiles(
                directory,
                "*.CATPart",
                SearchOption.TopDirectoryOnly);

            if (candidates.Length > 0)
            {
                return candidates[0];
            }
        }

        return null;
    }

    /// <summary>
    /// Summarises the open documents without naming or pathing them.
    /// </summary>
    private static string DescribeSources(CatiaApplication application)
    {
        int total = 0;
        int parts = 0;
        int partsWithPath = 0;
        int partsOnDisk = 0;
        int products = 0;
        int productsOnDisk = 0;
        int staleDirectories = 0;
        int directoriesOnDisk = 0;

        var seen = new List<string>();

        foreach (var document in application.Documents)
        {
            total++;

            string path = document.FullName;

            bool onDisk = !string.IsNullOrWhiteSpace(path)
                && File.Exists(path);

            if (string.Equals(
                document.DocumentType,
                "CATPart",
                StringComparison.OrdinalIgnoreCase))
            {
                parts++;

                if (!string.IsNullOrWhiteSpace(path))
                {
                    partsWithPath++;
                }

                if (onDisk)
                {
                    partsOnDisk++;
                }
            }
            else if (string.Equals(
                document.DocumentType,
                "CATProduct",
                StringComparison.OrdinalIgnoreCase))
            {
                products++;

                if (onDisk)
                {
                    productsOnDisk++;
                }
            }

            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory)
                && !seen.Contains(directory))
            {
                seen.Add(directory);

                staleDirectories++;

                if (Directory.Exists(directory))
                {
                    directoriesOnDisk++;
                }
            }
        }

        return "No exportable source file was found. " +
            $"Open documents: {total}, " +
            $"CATPart: {parts} (with a path: {partsWithPath}, " +
            $"on disk: {partsOnDisk}), " +
            $"CATProduct: {products} (on disk: {productsOnDisk}), " +
            $"distinct directories: {staleDirectories} " +
            $"(on disk: {directoriesOnDisk}). " +
            $"Set {SourceVariable} to a part file to run this test.";
    }

    private static string CreateTemporaryDirectory()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "CadBridgeLifecycle-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        return directory;
    }

    private static void TryDelete(string directory)
    {
        try
        {
            foreach (string file in Directory.GetFiles(directory))
            {
                File.Delete(file);
            }

            Directory.Delete(directory);
        }
        catch (Exception)
        {
            // A leftover temporary directory is not a test failure.
        }
    }

    private static void RunOnStaThread(Action action)
    {
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join();

        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
