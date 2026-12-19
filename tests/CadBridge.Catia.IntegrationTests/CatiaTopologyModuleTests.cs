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

            var body = part!.Bodies.Item(1);

            var services = part.PartServices;

            var faces = services.GetSubElements(
                body,
                SubElementDimension.Face);

            if (faces.Count == 0)
            {
                _output.WriteLine("The body has no face.");

                return;
            }

            string label = faces.Item(1).DisplayName;

            _output.WriteLine($"Label of the first face: '{label}'");

            var boundary = body.Shapes.GetBoundary(label);

            _output.WriteLine($"Boundary: '{boundary.DisplayName}'");

            var planar = boundary.AsFace()?.AsPlanarFace();

            if (planar is not null)
            {
                _output.WriteLine(
                    "Origin: " +
                    string.Join(", ", planar.GetOrigin()));

                _output.WriteLine(
                    "First axis: " +
                    string.Join(", ", planar.GetFirstAxis()));

                _output.WriteLine(
                    "Second axis: " +
                    string.Join(", ", planar.GetSecondAxis()));
            }

            var cylindrical = boundary.AsFace()?.AsCylindricalFace();

            if (cylindrical is not null)
            {
                _output.WriteLine(
                    "Origin: " +
                    string.Join(", ", cylindrical.GetOrigin()));

                _output.WriteLine(
                    "Direction: " +
                    string.Join(", ", cylindrical.GetDirection()));
            }

            var rectilinear = boundary.AsEdge()?.AsRectilinearEdge();

            if (rectilinear is not null)
            {
                _output.WriteLine(
                    "Origin: " +
                    string.Join(", ", rectilinear.GetOrigin()));

                _output.WriteLine(
                    "Direction: " +
                    string.Join(", ", rectilinear.GetDirection()));
            }

            Assert.False(string.IsNullOrWhiteSpace(boundary.DisplayName));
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
