using System.Runtime.ExceptionServices;
using CadBridge.Catia.Parts;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the enumeration of the sub elements of a body against a live
/// CATIA session. The test only reads.
/// </summary>
public class CatiaPartServicesTopologyTests
{
    private readonly ITestOutputHelper _output;

    public CatiaPartServicesTopologyTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void TheBody_ReturnsItsVerticesEdgesAndFaces()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var part = FindOpenPart(application);

            Assert.NotNull(part);

            var body = part!.Bodies.Item(1);

            _output.WriteLine($"Body: '{body.Name}'");

            var services = part.PartServices;

            foreach (var dimension in new[]
            {
                SubElementDimension.Vertex,
                SubElementDimension.Edge,
                SubElementDimension.Face,
            })
            {
                var elements = services.GetSubElements(body, dimension);

                _output.WriteLine(
                    $"{dimension}: {elements.Count} sub elements");

                int shown = 0;

                foreach (var element in elements)
                {
                    if (shown >= 5)
                    {
                        _output.WriteLine("  ...");

                        break;
                    }

                    shown++;

                    _output.WriteLine($"  {element.DisplayName}");
                }
            }
        });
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
