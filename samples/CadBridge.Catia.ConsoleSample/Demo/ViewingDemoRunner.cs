using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Viewing;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Runs a short read only tour of the viewing module and prints
/// what it sees. It is the program behind the viewing example in
/// the documentation.
/// </summary>
internal static class ViewingDemoRunner
{
    private const string AssemblyFile = "Assembly.CATProduct";

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia viewing demo");
        Console.WriteLine("=============================");

        using var catia = CatiaApplication.Connect();

        Console.WriteLine();
        Console.WriteLine("Session");
        Console.WriteLine($"  CATIA : {catia.Caption}");

        Document? opened = null;

        try
        {
            if (TestDataLocator.Has(AssemblyFile))
            {
                opened = catia.Documents.Open(
                    TestDataLocator.PathOf(AssemblyFile));

                Console.WriteLine(
                    $"  Opened : {Path.GetFileName(opened.FullName)}");
            }

            return Tour(catia);
        }
        finally
        {
            opened?.Close();
        }
    }

    private static int Tour(CatiaApplication catia)
    {
        var document = catia.ActiveDocument;

        Console.WriteLine($"  Document : {document.Name}");

        var cameras = document.Cameras;

        Console.WriteLine($"  Cameras : {cameras.Count}");

        foreach (var camera in cameras)
        {
            Console.WriteLine($"    type {camera.Type}, name '{camera.Name}'");
        }

        var window = catia.ActiveWindow;

        if (window is null)
        {
            Console.WriteLine();
            Console.WriteLine("There is no active window.");

            return 3;
        }

        Console.WriteLine($"  Window : '{window.Caption}'");

        var viewer = window.ActiveViewer;

        if (viewer is null)
        {
            Console.WriteLine();
            Console.WriteLine("The active window has no viewer.");

            return 3;
        }

        Console.WriteLine($"  Viewer : {viewer.Width}x{viewer.Height}");

        Console.WriteLine();
        Console.WriteLine("Three dimensional viewer");

        Viewer3D viewer3D;

        try
        {
            viewer3D = viewer.AsViewer3D();
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("  The active viewer is not three dimensional.");

            return 3;
        }

        Console.WriteLine($"  Near limit        : {viewer3D.NearLimit}");
        Console.WriteLine($"  Far limit         : {viewer3D.FarLimit}");
        Console.WriteLine($"  Lighting intensity: {viewer3D.LightingIntensity}");
        Console.WriteLine($"  Lighting mode     : {viewer3D.LightingMode}");
        Console.WriteLine($"  Rendering mode    : {viewer3D.RenderingMode}");
        Console.WriteLine($"  Navigation style  : {viewer3D.NavigationStyle}");
        Console.WriteLine($"  Clipping mode     : {viewer3D.ClippingMode}");
        Console.WriteLine($"  Light sources     : {viewer3D.LightSources.Count}");

        var viewpoint = viewer3D.Viewpoint3D;

        if (viewpoint is null)
        {
            Console.WriteLine("  The viewer has no viewpoint.");

            return 3;
        }

        Console.WriteLine(
            $"  Origin            : " +
            string.Join(", ", viewpoint.GetOrigin()));

        Console.WriteLine(
            $"  Sight direction   : " +
            string.Join(", ", viewpoint.GetSightDirection()));

        Console.WriteLine(
            $"  Up direction      : " +
            string.Join(", ", viewpoint.GetUpDirection()));

        Console.WriteLine($"  Focus distance    : {viewpoint.FocusDistance}");
        Console.WriteLine($"  Zoom              : {viewpoint.Zoom}");
        Console.WriteLine($"  Field of view     : {viewpoint.FieldOfView}");
        Console.WriteLine($"  Projection        : {viewpoint.ProjectionMode}");

        return 0;
    }
}
