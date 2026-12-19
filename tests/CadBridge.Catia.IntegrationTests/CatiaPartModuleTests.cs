using System.Runtime.ExceptionServices;
using CadBridge.Catia.Documents;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the part module against a CATIA part document.
/// The tests only read the session, they never modify a document.
/// </summary>
public class CatiaPartModuleTests(ITestOutputHelper output)
{
    private readonly ITestOutputHelper _output = output;

    [Fact]
    public void PartDocument_ListsTheBodiesOfAnOpenPart()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partDocument = part!.AsPartDocument();

            var partObject = partDocument.Part;

            var bodies = partObject.Bodies;

            int count = bodies.Count;

            _output.WriteLine($"Bodies: {count}");

            for (int index = 1; index <= count; index++)
            {
                var body = bodies.Item(index);

                Assert.NotEmpty(body.Name);
            }
        });
    }

    [Fact]
    public void PartDocument_ExposesTheProductOfThePart()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partDocument = part!.AsPartDocument();

            var product = partDocument.Product;

            _output.WriteLine(
                $"Product: {product.Name} / {product.PartNumber}");

            Assert.NotEmpty(product.Name);
        });
    }

    [Fact]
    public void Part_ExposesItsGeometryCollections()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partObject = part!.AsPartDocument().Part;

            var geometricElements = partObject.GeometricElements;

            int geometricCount = geometricElements.Count;

            _output.WriteLine(
                $"Geometric elements: {geometricCount}");

            for (int index = 1;
                index <= geometricCount;
                index++)
            {
                Assert.NotEmpty(
                    geometricElements.Item(index).Name);
            }

            var axisSystems = partObject.AxisSystems;

            int axisCount = axisSystems.Count;

            _output.WriteLine($"Axis systems: {axisCount}");

            for (int index = 1; index <= axisCount; index++)
            {
                var axisSystem = axisSystems.Item(index);

                Assert.NotEmpty(axisSystem.Name);

                _output.WriteLine(
                    $"  {axisSystem.Name} " +
                    $"current: {axisSystem.IsCurrent}");
            }

            var hybridBodies = partObject.HybridBodies;

            _output.WriteLine(
                $"Hybrid bodies: {hybridBodies.Count}");

            var bodies = partObject.Bodies;

            for (int index = 1; index <= bodies.Count; index++)
            {
                var body = bodies.Item(index);

                _output.WriteLine(
                    $"  body {body.Name} " +
                    $"shapes: {body.Shapes.Count}");
            }
        });
    }

    [Fact]
    public void Part_FindsAnObjectByName()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partObject = part!.AsPartDocument().Part;

            var bodies = partObject.Bodies;

            Assert.True(bodies.Count > 0);

            string name = bodies.Item(1).Name;

            Assert.NotEmpty(name);

            var found = partObject.FindObjectByName(name);

            _output.WriteLine(
                $"Found '{name}': " +
                (found is null ? "null" : found.Name));

            Assert.NotNull(found);
        });
    }

    [Fact]
    public void Part_ExposesParametersAndRelations()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partObject = part!.AsPartDocument().Part;

            var parameters = partObject.Parameters;

            _output.WriteLine($"Parameters: {parameters.Count}");

            for (int index = 1;
                index <= parameters.Count;
                index++)
            {
                var parameter = parameters.Item(index);

                _output.WriteLine(
                    $"  {parameter.Name} = " +
                    $"{parameter.ValueAsString} " +
                    $"(read only: {parameter.IsReadOnly})");
            }

            var relations = partObject.Relations;

            _output.WriteLine($"Relations: {relations.Count}");

            for (int index = 1; index <= relations.Count; index++)
            {
                var relation = relations.Item(index);

                _output.WriteLine(
                    $"  {relation.Name} " +
                    $"(const: {relation.IsConst}, " +
                    $"activated: {relation.IsActivated})");
            }
        });
    }

    [Fact]
    public void Document_ExposesItsSelection()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            var selection = document.Selection;

            int count = selection.Count;

            _output.WriteLine($"Selected elements: {count}");

            for (int index = 1; index <= count; index++)
            {
                Assert.NotEmpty(selection.Item(index).Name);
            }
        });
    }

    [Fact]
    public void HybridBody_ExposesItsHybridShapes()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partObject = part!.AsPartDocument().Part;

            var hybridBodies = partObject.HybridBodies;

            _output.WriteLine($"Hybrid bodies: {hybridBodies.Count}");

            for (int index = 1;
                index <= hybridBodies.Count;
                index++)
            {
                var hybridBody = hybridBodies.Item(index);

                var shapes = hybridBody.HybridShapes;

                _output.WriteLine(
                    $"  {hybridBody.Name}: shapes {shapes.Count}");

                for (int shapeIndex = 1;
                    shapeIndex <= shapes.Count;
                    shapeIndex++)
                {
                    Assert.NotEmpty(
                        shapes.Item(shapeIndex).Name);
                }
            }
        });
    }

    [Fact]
    public void AsPartDocument_OnAnAssembly_IsRejected()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            if (!document.IsAssemblyDocument())
            {
                // The active document is a part, so the check cannot run.
                return;
            }

            Assert.Throws<InvalidOperationException>(
                () => document.AsPartDocument());
        });
    }

    private static Document? FindOpenPart(
        CadBridge.Catia.CatiaApplication application)
    {
        foreach (var document in application.Documents)
        {
            if (string.Equals(
                document.DocumentType,
                "CATPart",
                StringComparison.OrdinalIgnoreCase))
            {
                return document;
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
