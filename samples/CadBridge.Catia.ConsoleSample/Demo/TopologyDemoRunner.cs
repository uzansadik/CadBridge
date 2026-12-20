using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Sketches;
using CadBridge.Catia.Topology;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Runs a read only tour of the topology module and prints what it
/// sees. It is the manual way to check the part services against a
/// live CATIA session without the test runner.
/// </summary>
internal static class TopologyDemoRunner
{
    private static readonly string[] Files =
    {
        "Box.CATPart",
        "Cylinder.CATPart",
        "SketchPlane.CATPart",
    };

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia topology demo");
        Console.WriteLine("==============================");

        using var catia = CatiaApplication.Connect();

        Console.WriteLine();
        Console.WriteLine("Session");
        Console.WriteLine($"  CATIA : {catia.Caption}");

        int visited = 0;

        foreach (string file in Files)
        {
            if (!TestDataLocator.Has(file))
            {
                Console.WriteLine();
                Console.WriteLine($"{file} is not in the test data folder.");

                continue;
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(file);

            Document opened = catia.Documents.Open(
                TestDataLocator.PathOf(file));

            try
            {
                visited++;

                var part = opened.AsPartDocument().Part;

                Tour(part);
            }
            catch (Exception exception)
            {
                Console.WriteLine($"  failed : {Describe(exception)}");
            }
            finally
            {
                opened.Close();
            }
        }

        return visited > 0 ? 0 : 3;
    }

    private static int Tour(Part part)
    {
        var bodies = part.Bodies;

        Console.WriteLine($"  Bodies : {bodies.Count}");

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

        foreach (var dimension in new[]
        {
            SubElementDimension.Vertex,
            SubElementDimension.Edge,
            SubElementDimension.Face,
        })
        {
            Console.WriteLine();
            Console.WriteLine($"{dimension}");

            foreach (bool duplicates in new[] { false, true })
            {
                Console.WriteLine($"  duplicates {duplicates}");

                try
                {
                    var elements = services.GetSubElements(
                        body,
                        dimension,
                        duplicates);

                    Console.WriteLine($"    count : {elements.Count}");

                    int shown = 0;

                    foreach (var element in elements)
                    {
                        if (shown >= 8)
                        {
                            Console.WriteLine("    ...");

                            break;
                        }

                        shown++;

                        Console.WriteLine($"    {element.DisplayName}");
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"    failed : {Describe(exception)}");
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("The boundary of the first face");

        try
        {
            var faces = services.GetSubElements(
                body,
                SubElementDimension.Face);

            var reference = faces.Item(1);

            Console.WriteLine($"  display name : {reference.DisplayName}");

            var boundary = reference.AsBoundary();

            Console.WriteLine($"  is a boundary : {boundary is not null}");

            if (boundary is not null)
            {
                var planar = boundary.AsFace()?.AsPlanarFace();

                if (planar is not null)
                {
                    Console.WriteLine(
                        "  origin : " +
                        string.Join(", ", planar.GetOrigin()));

                    Console.WriteLine(
                        "  first axis : " +
                        string.Join(", ", planar.GetFirstAxis()));

                    Console.WriteLine(
                        "  second axis : " +
                        string.Join(", ", planar.GetSecondAxis()));
                }

                var cylindrical = boundary.AsFace()?.AsCylindricalFace();

                if (cylindrical is not null)
                {
                    Console.WriteLine(
                        "  origin : " +
                        string.Join(", ", cylindrical.GetOrigin()));

                    Console.WriteLine(
                        "  direction : " +
                        string.Join(", ", cylindrical.GetDirection()));
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"  failed : {Describe(exception)}");
        }

        Console.WriteLine();
        Console.WriteLine("The labels the shape collection accepts");

        foreach (string label in new[]
        {
            "Face1", "Edge1", "Vertex1",
            "Face of Pad.1", "the face of Pad.1",
        })
        {
            try
            {
                var found = body.Shapes.GetBoundary(label);

                Console.WriteLine(
                    $"  '{label}' -> {found.DisplayName}");
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"  '{label}' -> {Describe(exception)}");
            }
        }

        ProbeSketches(part, body);

        return 0;
    }

    private static void ProbeSketches(Part part, Body body)
    {
        Console.WriteLine();
        Console.WriteLine("The sketches of the part");

        var collections = new List<SketchCollection>();

        var bodySketches = body.Sketches;

        Console.WriteLine($"  the body has {bodySketches.Count} sketches");

        if (bodySketches.Count > 0)
        {
            collections.Add(bodySketches);
        }

        foreach (var hybrid in part.HybridBodies)
        {
            var hybridSketches = hybrid.HybridSketches;

            Console.WriteLine(
                $"  '{hybrid.Name}' has {hybridSketches.Count} hybrid sketches");

            if (hybridSketches.Count > 0)
            {
                collections.Add(hybridSketches);
            }
        }

        foreach (var collection in collections)
        {
            var labels = new List<string>();

            CollectSketchLabels(collection, labels);

            for (int index = 1; index <= collection.Count; index++)
            {
                labels.Add(collection.Item(index).Name);
            }

            foreach (string label in labels)
            {
                try
                {
                    var boundary = collection.GetBoundary(label);

                    Console.WriteLine(
                        $"  '{label}' -> {boundary.DisplayName}");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(
                        $"  '{label}' -> {Describe(exception)}");
                }
            }
        }
    }

    private static void CollectSketchLabels(
        SketchCollection sketches,
        List<string> labels)
    {
        for (int index = 1; index <= sketches.Count; index++)
        {
            var sketch = sketches.Item(index);

            Console.WriteLine($"    sketch '{sketch.Name}'");

            foreach (var element in sketch.GeometricElements)
            {
                labels.Add(element.Name);

                Console.WriteLine(
                    $"      element '{element.Name}' " +
                    $"type {element.GeometricType}");
            }
        }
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
