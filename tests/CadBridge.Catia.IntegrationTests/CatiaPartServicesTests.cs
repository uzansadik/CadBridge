using System.Runtime.ExceptionServices;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the part services against a live CATIA session.
/// The test only reads the topology of an open part.
/// </summary>
public class CatiaPartServicesTests
{
    private readonly ITestOutputHelper _output;

    public CatiaPartServicesTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact(Skip = "The part services object could not be obtained. " +
        "The call fails with RPC_E_SERVERFAULT on CATIA V5 B32. " +
        "See the project state for every route that was tried.")]
    public void PartServices_ReturnsTheSubElementsOfAShape()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var part = FindOpenPart(application);

            Assert.NotNull(part);

            var body = part!.Bodies.Item(1);

            var shapes = body.Shapes;

            _output.WriteLine($"Shapes of {body.Name}: {shapes.Count}");

            Assert.True(shapes.Count > 0);

            var shape = shapes.Item(1);

            var services = part.PartServices;

            _output.WriteLine(
                $"Part services created: " +
                $"{services.GetType().Name}");

            foreach (int dimension in new[] { 1, 2, 3 })
            {
                var elements = services.GetSubElements(shape, dimension);

                _output.WriteLine(
                    $"Dimension {dimension}: {elements.Count} elements");

                foreach (var element in elements)
                {
                    _output.WriteLine($"  {element.DisplayName}");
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
