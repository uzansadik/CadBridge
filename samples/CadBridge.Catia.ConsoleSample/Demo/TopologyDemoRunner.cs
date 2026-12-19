using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Topology;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Runs a read only tour of the topology module and prints what it
/// sees. It is the manual way to check the part services against a
/// live CATIA session without the test runner.
/// </summary>
internal static class TopologyDemoRunner
{
    private const string BoxFile = "Box.CATPart";

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia topology demo");
        Console.WriteLine("==============================");

        using var catia = CatiaApplication.Connect();

        Console.WriteLine();
        Console.WriteLine("Session");
        Console.WriteLine($"  CATIA : {catia.Caption}");

        Document? opened = null;

        try
        {
            if (TestDataLocator.Has(BoxFile))
            {
                opened = catia.Documents.Open(
                    TestDataLocator.PathOf(BoxFile));

                Console.WriteLine(
                    $"  Opened : {Path.GetFileName(opened.FullName)}");
            }

            var part = FindOpenPart(catia);

            if (part is null)
            {
                Console.WriteLine();
                Console.WriteLine("There is no open CATPart document.");

                return 3;
            }

            return Tour(part);
        }
        finally
        {
            opened?.Close();
        }
    }

    private static int Tour(Part part)
    {
        var bodies = part.Bodies;

        Console.WriteLine($"  Part : {bodies.Count} bodies");

        if (bodies.Count == 0)
        {
            return 3;
        }

        var body = bodies.Item(1);

        Console.WriteLine($"  Body : '{body.Name}'");

        PartServices services;

        try
        {
            services = part.PartServices;
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Part services: {exception.Message}");

            return 3;
        }

        Console.WriteLine("  Part services: acquired");

        string? firstFaceLabel = null;

        foreach (var dimension in new[]
        {
            SubElementDimension.Vertex,
            SubElementDimension.Edge,
            SubElementDimension.Face,
        })
        {
            Console.WriteLine();
            Console.WriteLine($"{dimension}");

            try
            {
                var elements = services.GetSubElements(body, dimension);

                Console.WriteLine($"  count : {elements.Count}");

                int shown = 0;

                foreach (var element in elements)
                {
                    if (shown >= 5)
                    {
                        Console.WriteLine("  ...");

                        break;
                    }

                    shown++;

                    Console.WriteLine($"  {element.DisplayName}");

                    if (dimension == SubElementDimension.Face
                        && firstFaceLabel is null)
                    {
                        firstFaceLabel = element.DisplayName;
                    }
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"  failed : {Describe(exception)}");
            }
        }

        if (firstFaceLabel is null)
        {
            Console.WriteLine();
            Console.WriteLine("The body has no face.");

            return 3;
        }

        Console.WriteLine();
        Console.WriteLine("The boundary of the first face");

        try
        {
            var boundary = body.Shapes.GetBoundary(firstFaceLabel);

            Console.WriteLine($"  boundary : {boundary.DisplayName}");

            var planar = boundary.AsFace()?.AsPlanarFace();

            if (planar is not null)
            {
                Console.WriteLine(
                    $"  origin : {string.Join(", ", planar.GetOrigin())}");

                Console.WriteLine(
                    $"  first axis : " +
                    $"{string.Join(", ", planar.GetFirstAxis())}");

                Console.WriteLine(
                    $"  second axis : " +
                    $"{string.Join(", ", planar.GetSecondAxis())}");
            }

            var cylindrical = boundary.AsFace()?.AsCylindricalFace();

            if (cylindrical is not null)
            {
                Console.WriteLine(
                    $"  origin : {string.Join(", ", cylindrical.GetOrigin())}");

                Console.WriteLine(
                    $"  direction : " +
                    $"{string.Join(", ", cylindrical.GetDirection())}");
            }

            var rectilinear = boundary.AsEdge()?.AsRectilinearEdge();

            if (rectilinear is not null)
            {
                Console.WriteLine(
                    $"  origin : {string.Join(", ", rectilinear.GetOrigin())}");

                Console.WriteLine(
                    $"  direction : " +
                    $"{string.Join(", ", rectilinear.GetDirection())}");
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"  failed : {Describe(exception)}");
        }

        return 0;
    }

    private static string Describe(Exception exception)
    {
        return exception is System.Runtime.InteropServices.COMException com
            ? $"{com.Message} ({com.HResult:X8})"
            : $"{exception.GetType().Name}: {exception.Message}";
    }

    private static Part? FindOpenPart(CatiaApplication application)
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
}
