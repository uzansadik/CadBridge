using System.Reflection;
using System.Runtime.InteropServices;
using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parts;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Compares the calling conventions of the part services. The test
/// only reads. It reports what each variant answers. The tool exists
/// because the COM binder of .NET has its own rules about the return
/// type of a member.
/// </summary>
internal static class ServicesProbeRunner
{
    private const string BoxFile = "Box.CATPart";

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia part services probe");
        Console.WriteLine("===================================");

        using var catia = CatiaApplication.Connect();

        var document = catia.Documents.Open(
            TestDataLocator.PathOf(BoxFile));

        try
        {
            var part = document.AsPartDocument().Part;

            var body = part.Bodies.Item(1);

            var shapes = body.Shapes;

            Console.WriteLine($"Body: '{body.Name}'");
            Console.WriteLine($"Shapes: {shapes.Count}");

            object raw = part.PartServices.RawCom;

            Console.WriteLine($"Services type: {raw.GetType().FullName}");
            Console.WriteLine($"Is IComAnyObject: {raw is IComAnyObject}");
            Console.WriteLine(
                $"Is IComPartServices: {raw is IComPartServices}");

            object bodyRaw = body.RawCom;
            object shapeRaw = shapes.Item(1).RawCom;

            Try(
                "the contract of the library",
                () => ((IComPartServices)raw).GetSubElements(
                    bodyRaw,
                    2,
                    true));

            Try(
                "the member by name",
                () => raw.GetType().InvokeMember(
                    "GetSubElements",
                    BindingFlags.InvokeMethod,
                    null,
                    raw,
                    new object[] { bodyRaw, 2, true }));

            Try(
                "the member by name with a shape",
                () => raw.GetType().InvokeMember(
                    "GetSubElements",
                    BindingFlags.InvokeMethod,
                    null,
                    raw,
                    new object[] { shapeRaw, 2, true }));

            object? collected = null;

            try
            {
                collected = ((IComPartServices)raw).GetSubElements(
                    bodyRaw,
                    2,
                    true);
            }
            catch (Exception exception)
            {
                Console.WriteLine($"collect failed : {exception.Message}");
            }

            if (collected is not null)
            {
                Console.WriteLine();
                Console.WriteLine("The returned collection");
                Console.WriteLine(
                    $"  is IComCollection : {collected is IComCollection}");
                Console.WriteLine(
                    $"  is IComAnyObject : {collected is IComAnyObject}");

                Try(
                    "the item by name",
                    () => collected.GetType().InvokeMember(
                        "Item",
                        BindingFlags.InvokeMethod,
                        null,
                        collected,
                        new object[] { 1 }));

                Try(
                    "the count through the collection",
                    () => ((IComCollection)collected).Count);

                Try(
                    "the item by name of the collection",
                    () =>
                    {
                        string index = "1";

                        return ((IComCollection)collected).GetItem(ref index);
                    });
            }

            ProbeLabels(part, body, shapes);

            ProbeBrepNames(part, body, shapes);
        }
        finally
        {
            document.Close();
        }

        return 0;
    }

    private static void ProbeLabels(Part part, Body body, ShapeCollection shapes)
    {
        Console.WriteLine();
        Console.WriteLine("The labels of the boundaries");

        var services = part.PartServices;

        var faces = services.GetSubElements(
            body,
            SubElementDimension.Face);

        if (faces.Count == 0)
        {
            Console.WriteLine("  the body has no face");

            return;
        }

        var reference = faces.Item(1);

        Console.WriteLine($"  display name : {reference.DisplayName}");
        Console.WriteLine($"  name : {reference.Name}");

        ProbeInterfaces(reference);

        ProbeHybridShapes(part);

        ProbeBrepNames(part, body, shapes);

        foreach (string label in new[]
        {
            "Face",
            "Face.1",
            "Edge.1",
            "Vertex.1",
            "Face of Pad.1",
            "the face of Pad.1",
            "Face1",
        })
        {
            Try(
                $"CreateReferenceFromName('{label}')",
                () => part.CreateReferenceFromName(label));

            Try(
                $"CreateReferenceFromBRepName('{label}')",
                () => part.CreateReferenceFromBRepName(
                    label,
                    shapes.Item(1)));

            Try(
                $"GetBoundary('{label}')",
                () => body.Shapes.GetBoundary(label));
        }
    }

    private static void ProbeHybridShapes(Part part)
    {
        Console.WriteLine();
        Console.WriteLine("The hybrid shapes of the part");

        var names = new List<string>();

        foreach (var hybrid in part.HybridBodies)
        {
            Console.WriteLine($"  hybrid body : '{hybrid.Name}'");

            foreach (var shape in hybrid.HybridShapes)
            {
                names.Add(shape.Name);

                Console.WriteLine($"    hybrid shape : '{shape.Name}'");
            }
        }

        if (names.Count == 0)
        {
            Console.WriteLine("  the part has no hybrid shape");

            return;
        }

        var hybridShapes = part.HybridBodies.Item(1).HybridShapes;

        foreach (string label in names)
        {
            Try(
                $"the boundary of the hybrid shape '{label}'",
                () => hybridShapes.GetBoundary(label));
        }
    }

    private static void ProbeBrepNames(
        Part part,
        Body body,
        ShapeCollection shapes)
    {
        Console.WriteLine();
        Console.WriteLine("The BRep names of the CATIA macro");

        // The string is taken from the macro that CATIA ships with
        // the documentation, the edge fillet use case. It names the
        // pad Pad.1 and the sketch Sketch.1 of the part.
        const string Edge =
            "REdge:(Edge:(Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;1)));None:());"
            + "Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;2)));None:());"
            + "None:(Limits1:();Limits2:()));"
            + "WithTemporaryBody;WithoutBuildError;"
            + "WithSelectingFeatureSupport";

        const string Face =
            "FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:());"
            + "WithTemporaryBody;WithoutBuildError;"
            + "WithInitialFeatureSupport;MonoFond;"
            + "MFBRepVersion_CXR13)";

        const string FaceSp2 =
            "FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:());"
            + "WithTemporaryBody;WithoutBuildError;"
            + "WithInitialFeatureSupport;MonoFond;"
            + "MFBRepVersion_CXR3_SP2)";

        Shape? context = null;

        try
        {
            context = shapes.Item("Pad.1");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"  no Pad.1 : {exception.Message}");
        }

        foreach (string name in new[] { Edge, Face, FaceSp2 })
        {
            Console.WriteLine($"  {name[..Math.Min(name.Length, 40)]}...");

            if (context is not null)
            {
                Try(
                    "  CreateReferenceFromBRepName",
                    () => part.CreateReferenceFromBRepName(name, context));

                ProbeCreatedReference(part, body, name, context);
            }

            Try(
                "  GetBoundary",
                () => body.Shapes.GetBoundary(name));
        }
    }

    private static void ProbeCreatedReference(
        Part part,
        Body body,
        string brepName,
        Shape context)
    {
        Reference? reference;

        try
        {
            reference = part.CreateReferenceFromBRepName(brepName, context);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"    the reference failed : {exception.Message}");

            return;
        }

        if (reference is null)
        {
            Console.WriteLine("    the reference is null");

            return;
        }

        Console.WriteLine($"    display name : {reference.DisplayName}");
        Console.WriteLine($"    name : {reference.Name}");

        object raw = reference.RawCom;

        Console.WriteLine($"    is IComBoundary : {raw is IComBoundary}");
        Console.WriteLine($"    is IComFace : {raw is IComFace}");
        Console.WriteLine($"    is IComEdge : {raw is IComEdge}");
        Console.WriteLine(
            $"    is IComRectilinearEdge : {raw is IComRectilinearEdge}");

        if (raw is IComRectilinearEdge edge)
        {
            Try(
                "    the origin of the edge",
                () =>
                {
                    object[] buffer = new object[3];

                    edge.GetOrigin(ref buffer);

                    return string.Join(", ", buffer);
                });

            Try(
                "    the direction of the edge",
                () =>
                {
                    object[] buffer = new object[3];

                    edge.GetDirection(ref buffer);

                    return string.Join(", ", buffer);
                });
        }

        Try(
            "    GetBoundary with the display name",
            () => body.Shapes.GetBoundary(reference.DisplayName));
    }

    private static void ProbeInterfaces(Reference reference)
    {
        Console.WriteLine();
        Console.WriteLine("The interfaces of the reference");

        object raw = reference.RawCom;

        Console.WriteLine($"  is IComBoundary : {raw is IComBoundary}");
        Console.WriteLine($"  is IComFace : {raw is IComFace}");
        Console.WriteLine($"  is IComPlanarFace : {raw is IComPlanarFace}");
        Console.WriteLine(
            $"  is IComCylindricalFace : {raw is IComCylindricalFace}");
        Console.WriteLine($"  is IComEdge : {raw is IComEdge}");
        Console.WriteLine($"  is IComVertex : {raw is IComVertex}");

        if (raw is IComPlanarFace planar)
        {
            Try(
                "the origin of the planar face",
                () =>
                {
                    object[] buffer = new object[3];

                    planar.GetOrigin(ref buffer);

                    return string.Join(", ", buffer);
                });

            Try(
                "the first axis of the planar face",
                () =>
                {
                    object[] buffer = new object[3];

                    planar.GetFirstAxis(ref buffer);

                    return string.Join(", ", buffer);
                });
        }
    }

    private static void Try(string name, Func<object?> call)
    {
        Console.WriteLine();
        Console.WriteLine(name);

        try
        {
            object? result = call();

            if (result is null)
            {
                Console.WriteLine("  null");

                return;
            }

            Console.WriteLine($"  {result.GetType().FullName}");

            if (result is IComCollection collection)
            {
                Console.WriteLine($"  count {collection.Count}");
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"  {exception.GetType().Name}: {exception.Message}");

            if (exception is COMException com)
            {
                Console.WriteLine($"  HRESULT {com.HResult:X8}");
            }

            foreach (var line in (exception.StackTrace ?? string.Empty)
                .Split('\n'))
            {
                Console.WriteLine($"    {line.Trim()}");
            }
        }
    }
}
