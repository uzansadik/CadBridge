using System.Runtime.ExceptionServices;
using CadBridge.Catia.Parts;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the creation of a reference to a boundary of a shape against
/// a live CATIA session. The test only reads.
/// </summary>
/// <remarks>
/// The labels are the ones that CATIA uses. The form of the edge label
/// comes from the macro that CATIA ships with its documentation, the
/// edge fillet use case, and the form of the face label comes from the
/// change hole use case.
/// </remarks>
public class CatiaBoundaryReferenceTests
{
    private const string BoxFile = "Box.CATPart";

    private const string EdgeLabel =
        "REdge:(Edge:(Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;1)));None:());"
        + "Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;2)));None:());"
        + "None:(Limits1:();Limits2:()));"
        + "WithTemporaryBody;WithoutBuildError;"
        + "WithSelectingFeatureSupport";

    private const string FaceLabel =
        "FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:());"
        + "WithTemporaryBody;WithoutBuildError;"
        + "WithInitialFeatureSupport;MonoFond;"
        + "MFBRepVersion_CXR3_SP2)";

    private readonly ITestOutputHelper _output;

    public CatiaBoundaryReferenceTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void TheBox_ReturnsAReferenceToItsEdgeAndToItsFace()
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

                var context = body.Shapes.Item("Pad.1");

                var edge = part.CreateReferenceFromBRepName(
                    EdgeLabel,
                    context);

                Assert.NotNull(edge);

                _output.WriteLine($"Edge: {edge!.DisplayName}");
                _output.WriteLine($"Edge name: {edge.Name}");

                var face = part.CreateReferenceFromBRepName(
                    FaceLabel,
                    context);

                Assert.NotNull(face);

                _output.WriteLine($"Face: {face!.DisplayName}");
                _output.WriteLine($"Face name: {face.Name}");

                // CATIA answers with a normalised name. It carries the
                // same shape and it can be used as a label again.
                Assert.Contains("REdge:", edge.DisplayName);
                Assert.Contains("FSur:", face.DisplayName);
                Assert.StartsWith("CATIAReference", edge.Name);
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
