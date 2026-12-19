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
