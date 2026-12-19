using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Topology;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the topology module against a live CATIA session.
/// The test only reads the boundaries of an open part. It does not
/// change the document.
/// </summary>
public class CatiaTopologyModuleTests
{
    private static readonly string[] Labels =
    {
        "Face1", "Face2", "Face3",
        "Edge1", "Edge2", "Edge3",
        "Vertex1", "Vertex2", "Vertex3",
    };

    private readonly ITestOutputHelper _output;

    public CatiaTopologyModuleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Shapes_ReturnTheirBoundariesByLabel()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var part = FindOpenPart(application);

            Assert.NotNull(part);

            var bodies = part!.Bodies;

            _output.WriteLine($"Bodies: {bodies.Count}");

            if (bodies.Count == 0)
            {
                return;
            }

            var body = bodies.Item(1);

            var shapes = body.Shapes;

            _output.WriteLine($"Shapes of {body.Name}: {shapes.Count}");

            if (shapes.Count == 0)
            {
                return;
            }

            int found = 0;

            foreach (string label in Labels)
            {
                Boundary? boundary = null;

                try
                {
                    boundary = shapes.GetBoundary(label);
                }
                catch (InvalidOperationException)
                {
                    _output.WriteLine($"  {label}: no boundary");

                    continue;
                }
                catch (COMException exception)
                {
                    _output.WriteLine(
                        $"  {label}: {exception.Message} " +
                        $"({exception.HResult:X8})");

                    continue;
                }

                found++;

                _output.WriteLine(
                    $"  {label}: '{boundary.DisplayName}' " +
                    $"face={boundary.AsFace() is not null} " +
                    $"edge={boundary.AsEdge() is not null} " +
                    $"vertex={boundary.AsVertex() is not null}");

                var planar = boundary.AsFace()?.AsPlanarFace();

                if (planar is not null)
                {
                    _output.WriteLine(
                        $"    origin: " +
                        string.Join(", ", planar.GetOrigin()));

                    _output.WriteLine(
                        $"    first axis: " +
                        string.Join(", ", planar.GetFirstAxis()));

                    _output.WriteLine(
                        $"    second axis: " +
                        string.Join(", ", planar.GetSecondAxis()));
                }

                var cylindrical = boundary.AsFace()?.AsCylindricalFace();

                if (cylindrical is not null)
                {
                    _output.WriteLine(
                        $"    origin: " +
                        string.Join(", ", cylindrical.GetOrigin()));

                    _output.WriteLine(
                        $"    direction: " +
                        string.Join(", ", cylindrical.GetDirection()));
                }

                var rectilinear = boundary.AsEdge()?.AsRectilinearEdge();

                if (rectilinear is not null)
                {
                    _output.WriteLine(
                        $"    origin: " +
                        string.Join(", ", rectilinear.GetOrigin()));

                    _output.WriteLine(
                        $"    direction: " +
                        string.Join(", ", rectilinear.GetDirection()));
                }
            }

            Assert.True(
                found > 0,
                "No boundary of the shape could be read.");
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
