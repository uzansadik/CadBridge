using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Parts;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the topology module against a live CATIA session with a
/// prepared part. The test only reads. It opens the part, reads it and
/// closes it again, so the session keeps the same document count.
/// </summary>
public class CatiaTopologyModuleTests
{
    private const string BoxFile = "Box.CATPart";

    private readonly ITestOutputHelper _output;

    public CatiaTopologyModuleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void TheBox_ReturnsItsVerticesEdgesAndFaces()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(BoxFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var part = document.AsPartDocument().Part;

                var body = part.Bodies.Item(1);

                _output.WriteLine($"Body: '{body.Name}'");

                var services = part.PartServices;

                int vertices = services
                    .GetSubElements(body, SubElementDimension.Vertex)
                    .Count;

                int edges = services
                    .GetSubElements(body, SubElementDimension.Edge)
                    .Count;

                int faces = services
                    .GetSubElements(body, SubElementDimension.Face)
                    .Count;

                _output.WriteLine(
                    $"vertices {vertices}, edges {edges}, faces {faces}");

                Assert.Equal(8, vertices);
                Assert.Equal(12, edges);
                Assert.Equal(6, faces);
            }
            finally
            {
                document.Close();
            }
        });
    }

    [Fact]
    public void TheBox_ReturnsItsBoundariesByLabel()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(BoxFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var part = document.AsPartDocument().Part;

                var body = part.Bodies.Item(1);

                var services = part.PartServices;

                var faces = services.GetSubElements(
                    body,
                    SubElementDimension.Face);

                Assert.True(faces.Count > 0);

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

                Assert.False(string.IsNullOrWhiteSpace(boundary.DisplayName));
            }
            finally
            {
                document.Close();
            }
        });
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
