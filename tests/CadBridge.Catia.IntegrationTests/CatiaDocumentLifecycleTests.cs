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
    [Fact]
    public void DocumentLifecycle_WorksOnTemporaryFiles()
    {
        RunOnStaThread(() =>
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "CadBridgeLifecycle-" + Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(directory);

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

                    string export = Path.Combine(
                        directory,
                        "Export.step");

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

                    derived.ExportData(export, "STEP");

                    Assert.True(
                        File.Exists(export),
                        "ExportData did not create the file.");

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
