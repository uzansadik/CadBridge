using CadBridge.Catia.ConsoleSample.Benchmark;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Topology;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Creates a PartDesign feature in a copy of a test part and reports
/// what happened. The copy lives in a temporary folder and is never
/// saved, so the part in the test data folder stays untouched.
/// </summary>
internal static class WriteDemoRunner
{
    private const string BoxFile = "Box.CATPart";

    // The form of the face reference is the one that CATIA uses in
    // the edge fillet use case of its own documentation. The face
    // number two of the pad is its top face.
    private const string TopFace =
        "RSur:(Face:(Brp:(Pad.1;2);None:());"
        + "WithTemporaryBody;WithoutBuildError;"
        + "WithSelectingFeatureSupport)";

    private const string BottomFace =
        "RSur:(Face:(Brp:(Pad.1;1);None:());"
        + "WithTemporaryBody;WithoutBuildError;"
        + "WithSelectingFeatureSupport)";

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia write demo");
        Console.WriteLine("==========================");

        if (!TestDataLocator.Has(BoxFile))
        {
            Console.WriteLine(
                $"The test file '{BoxFile}' is not in the test data folder.");

            return 3;
        }

        string directory = Path.Combine(
            Path.GetTempPath(),
            "CadBridgeWrite-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        string copy = Path.Combine(directory, BoxFile);

        File.Copy(TestDataLocator.PathOf(BoxFile), copy);

        Console.WriteLine($"  Copy : {copy}");

        try
        {
            using var catia = CatiaApplication.Connect();

            var document = catia.Documents.Open(copy);

            try
            {
                var part = document.AsPartDocument().Part;

                var body = part.Bodies.Item(1);

                var context = body.Shapes.Item("Pad.1");

                var factory = part.ShapeFactory;

                if (factory is null)
                {
                    Console.WriteLine("  The part has no shape factory.");

                    return 3;
                }

                Console.WriteLine(
                    $"  Body '{body.Name}' has {body.Shapes.Count} shapes");

                TryFeature(
                    "a pad on the top face",
                    () =>
                    {
                        var reference = part.CreateReferenceFromBRepName(
                            TopFace,
                            context);

                        return factory.AddNewPadFromRef(
                            reference ?? throw new InvalidOperationException(
                                "CATIA did not return the reference."),
                            5.0);
                    });

                Console.WriteLine(
                    $"  The body has {body.Shapes.Count} shapes now");

                TryFeature(
                    "a pocket on the bottom face",
                    () =>
                    {
                        var reference = part.CreateReferenceFromBRepName(
                            BottomFace,
                            context);

                        return factory.AddNewPocketFromRef(
                            reference ?? throw new InvalidOperationException(
                                "CATIA did not return the reference."),
                            5.0);
                    });

                Console.WriteLine(
                    $"  The body has {body.Shapes.Count} shapes now");
            }
            finally
            {
                document.Close();
            }
        }
        finally
        {
            foreach (string file in Directory.GetFiles(directory))
            {
                File.Delete(file);
            }

            Directory.Delete(directory);
        }

        Console.WriteLine("  The copy is deleted, the original is untouched.");

        return 0;
    }

    private static void TryFeature(string name, Func<object> create)
    {
        Console.WriteLine();
        Console.WriteLine($"  Creating {name}");

        try
        {
            var feature = create();

            Console.WriteLine($"    created : {feature}");
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"    failed : {exception.GetType().Name}: " +
                exception.Message);
        }
    }
}
