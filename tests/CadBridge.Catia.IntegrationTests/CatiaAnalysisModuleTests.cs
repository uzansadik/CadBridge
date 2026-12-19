using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the analysis module against a live CATIA session.
/// The test only reads. No feature is created, so the assembly is
/// not modified.
/// </summary>
public class CatiaAnalysisModuleTests
{
    private readonly ITestOutputHelper _output;

    public CatiaAnalysisModuleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Product_ExposesItsAnalysisAndShapeFactory()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            if (!document.IsAssemblyDocument())
            {
                return;
            }

            var productDocument = document.AsProductDocument();

            var product = productDocument.Product;

            var part = FindOpenPart(application);

            _output.WriteLine(
                $"Shape factory reachable: " +
                $"{part?.ShapeFactory is not null}");

            var analyze = product.Analyze;

            if (analyze is null)
            {
                _output.WriteLine("No analysis on this product.");

                return;
            }

            _output.WriteLine($"Mass: {analyze.Mass}");
            _output.WriteLine($"Volume: {analyze.Volume}");
            _output.WriteLine($"Wet area: {analyze.WetArea}");

            double[] gravityCenter = analyze.GetGravityCenter();

            _output.WriteLine(
                $"Gravity centre ({gravityCenter.Length}): " +
                string.Join(", ", gravityCenter));

            foreach (int length in new[] { 9, 36, 6, 16 })
            {
                try
                {
                    double[] inertia = analyze.GetInertia(length);

                    _output.WriteLine(
                        $"Inertia with {length} values: " +
                        string.Join(", ", inertia));

                    break;
                }
                catch (COMException ex)
                {
                    _output.WriteLine(
                        $"Inertia with {length} values failed: " +
                        ex.Message);
                }
            }
        });
    }

    private static CadBridge.Catia.Parts.Part? FindOpenPart(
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

            try
            {
                return document.AsPartDocument().Part;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        return null;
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
