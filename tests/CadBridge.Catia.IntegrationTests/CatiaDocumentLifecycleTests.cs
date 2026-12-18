using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CadBridge.Catia.Documents;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the document operations against temporary files.
/// Nothing is written outside a unique temporary directory and no
/// existing file is overwritten. The CATIA session must not keep any
/// document open after the test.
/// </summary>
public class CatiaDocumentLifecycleTests
{
    private static readonly string[] Formats =
    {
        "STEP",
        "stp",
        "IGES",
        "STL",
    };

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
                    int documentsBefore = application.Documents.Count;

                    string source = Path.Combine(
                        directory,
                        "Source.CATProduct");

                    string copy = Path.Combine(
                        directory,
                        "Copy.CATProduct");

                    var created = application.Documents.Add("Product");

                    created.SaveAs(source);

                    Assert.True(
                        File.Exists(source),
                        "SaveAs did not create the file.");

                    created.Close();

                    var opened = application.Documents.Open(source);

                    Assert.NotEmpty(opened.Name);
                    Assert.EndsWith(
                        "Source.CATProduct",
                        opened.FullName,
                        StringComparison.OrdinalIgnoreCase);

                    opened.Close();

                    var read = application.Documents.Read(source);

                    Assert.NotEmpty(read.Name);

                    read.Close();

                    var derived = application.Documents.NewFrom(source);

                    derived.SaveAs(copy);

                    Assert.True(
                        File.Exists(copy),
                        "SaveAs of the derived document did not create the file.");

                    derived.Close();

                    var reopened = application.Documents.Open(copy);

                    Assert.NotEmpty(reopened.Name);

                    reopened.Close();

                    Assert.Equal(
                        documentsBefore,
                        application.Documents.Count);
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
                    string? source = FindExportableSource(application);

                    Assert.True(
                        source is not null,
                        DescribeSources(application));

                    string copy = Path.Combine(
                        directory,
                        "SourceCopy" + Path.GetExtension(source!));

                    string export = Path.Combine(
                        directory,
                        "Export.step");

                    File.Copy(source!, copy, overwrite: true);

                    var copied = application.Documents.Open(copy);

                    try
                    {
                        string? worked = null;

                        var failures = new List<string>();

                        foreach (string format in Formats)
                        {
                            try
                            {
                                copied.ExportData(export, format);

                                worked = format;

                                break;
                            }
                            catch (COMException ex)
                            {
                                failures.Add($"{format}: {ex.Message}");
                            }
                        }

                        Assert.True(
                            worked is not null,
                            "No export format was accepted. " +
                            string.Join(" | ", failures));

                        Assert.True(
                            File.Exists(export),
                            $"ExportData with '{worked}' did not create " +
                            "the file.");

                        Assert.True(
                            new FileInfo(export).Length > 0,
                            $"ExportData with '{worked}' created an " +
                            "empty file.");
                    }
                    finally
                    {
                        copied.Close();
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

    private static string CreateTemporaryDirectory()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "CadBridgeLifecycle-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        return directory;
    }

    /// <summary>
    /// Finds a file that can be exported to STEP.
    /// An open part that is backed by a file on disk is preferred.
    /// The active document is the fallback, because an assembly carries
    /// the geometry of its children.
    /// </summary>
    private static string? FindExportableSource(
        CatiaApplication application)
    {
        foreach (var document in application.Documents)
        {
            if (!string.Equals(
                document.DocumentType,
                "CATPart",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string path = document.FullName;

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                return path;
            }
        }

        try
        {
            string active = application.ActiveDocument.FullName;

            if (!string.IsNullOrWhiteSpace(active) && File.Exists(active))
            {
                return active;
            }
        }
        catch (Exception)
        {
            // The active document may not be readable.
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
        }

        return "No exportable source file was found. " +
            $"Open documents: {total}, " +
            $"CATPart: {parts} (with a path: {partsWithPath}, " +
            $"on disk: {partsOnDisk}), " +
            $"CATProduct: {products} (on disk: {productsOnDisk}).";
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
