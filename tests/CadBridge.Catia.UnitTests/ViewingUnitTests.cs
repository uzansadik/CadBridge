using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.UnitTests.Fakes;
using CadBridge.Catia.Viewing;
using Xunit.Abstractions;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the viewing wrappers against a managed stand in for the
/// CATIA viewer. These tests never talk to CATIA.
/// </summary>
public class ViewingUnitTests
{
    private readonly ITestOutputHelper _output;

    public ViewingUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Viewer3D_ReadsTheOriginOfTheViewpoint()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            var viewpoint = viewer.Viewpoint3D;

            Assert.NotNull(viewpoint);

            double[] origin = viewpoint.GetOrigin();

            Assert.Equal(3, origin.Length);
            Assert.Equal(1.0, origin[0]);
            Assert.Equal(2.0, origin[1]);
            Assert.Equal(3.0, origin[2]);
        });
    }

    [Fact]
    public void Viewer3D_WritesTheOriginOfTheViewpoint()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            viewer.Viewpoint3D!.PutOrigin(new[] { 4.0, 5.0, 6.0 });

            Assert.Equal(new[] { 4.0, 5.0, 6.0 }, fake.Viewpoint.Origin);
        });
    }

    [Fact]
    public void Viewer3D_ReadsTheDirectionsOfTheViewpoint()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            var viewpoint = viewer.Viewpoint3D!;

            Assert.Equal(new[] { 0.0, 0.0, -1.0 }, viewpoint.GetSightDirection());
            Assert.Equal(new[] { 0.0, 1.0, 0.0 }, viewpoint.GetUpDirection());

            viewpoint.PutSightDirection(new[] { 1.0, 0.0, 0.0 });
            viewpoint.PutUpDirection(new[] { 0.0, 0.0, 1.0 });

            Assert.Equal(new[] { 1.0, 0.0, 0.0 }, fake.Viewpoint.Sight);
            Assert.Equal(new[] { 0.0, 0.0, 1.0 }, fake.Viewpoint.Up);
        });
    }

    [Fact]
    public void Viewer3D_TranslatesTheCamera()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            viewer.Translate(new[] { 1.0, 2.0, 3.0 });

            Assert.Equal(new[] { 1.0, 2.0, 3.0 }, fake.LastTranslation);
        });
    }

    [Fact]
    public void Viewer3D_RotatesTheCamera()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            viewer.Rotate(new[] { 0.0, 0.0, 1.0 }, 45.0);

            Assert.Equal(new[] { 0.0, 0.0, 1.0 }, fake.LastRotationAxis);
            Assert.Equal(45.0, fake.LastRotationAngle);
        });
    }

    [Fact]
    public void Viewer3D_MapsTheEnumeratedProperties()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            viewer.LightingMode = LightingMode.NeonLightSource;
            viewer.NavigationStyle = NavigationStyle.Fly;
            viewer.RenderingMode = RenderingMode.ShadingWithEdges;
            viewer.ClippingMode = ClippingMode.NearAndFar;

            Assert.Equal(
                (int)LightingMode.NeonLightSource,
                fake.LightingMode);

            Assert.Equal(
                (int)NavigationStyle.Fly,
                fake.NavigationStyle);

            Assert.Equal(
                (int)RenderingMode.ShadingWithEdges,
                fake.RenderingMode);

            Assert.Equal(
                (int)ClippingMode.NearAndFar,
                fake.ClippingMode);

            Assert.Equal(LightingMode.NeonLightSource, viewer.LightingMode);
            Assert.Equal(NavigationStyle.Fly, viewer.NavigationStyle);
            Assert.Equal(RenderingMode.ShadingWithEdges, viewer.RenderingMode);
            Assert.Equal(ClippingMode.NearAndFar, viewer.ClippingMode);
        });
    }

    [Fact]
    public void Viewer3D_ReadsTheLimitsAndTheLighting()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            Assert.Equal(1.0, viewer.NearLimit);
            Assert.Equal(1000.0, viewer.FarLimit);
            Assert.Equal(1.0, viewer.LightingIntensity);
            Assert.False(viewer.Foggy);
            Assert.False(viewer.Ground);

            viewer.NearLimit = 2.5;
            viewer.FarLimit = 2500.0;
            viewer.LightingIntensity = 0.75;
            viewer.Foggy = true;
            viewer.Ground = true;

            Assert.Equal(2.5, fake.NearLimit);
            Assert.Equal(2500.0, fake.FarLimit);
            Assert.Equal(0.75, fake.LightingIntensity);
            Assert.True(fake.Foggy);
            Assert.True(fake.Ground);
        });
    }

    [Fact]
    public void Viewer3D_ManagesTheLightSources()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var fake = new FakeComViewer3D();

            var viewer = new Viewer(session, fake).AsViewer3D();

            var lights = viewer.LightSources;

            Assert.Equal(0, lights.Count);

            lights.Add();
            lights.Add();

            Assert.Equal(2, lights.Count);

            double[] direction = lights.Item(1).GetDirection();

            Assert.Equal(new[] { 0.5, 0.5, 0.5 }, direction);

            lights.Remove(1);

            Assert.Equal(1, lights.Count);
        });
    }

    [Fact]
    public void Viewer_CreatesAThreeDimensionalCamera()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var viewer = new Viewer(session, new FakeComViewer3D());

            var camera = viewer.NewCamera();

            Assert.Equal(CameraType.ThreeDimensional, camera.Type);
        });
    }

    [Fact]
    public void Viewer_ReportsAViewerThatIsNotThreeDimensional()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var viewer = new Viewer(session, new FakePlainViewer());

            var exception = Assert.Throws<InvalidOperationException>(
                () => viewer.AsViewer3D());

            Assert.Contains("Viewer3D", exception.Message);
        });
    }

    [Fact]
    public void Viewer3D_RejectsAMissingVector()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var viewer = new Viewer(session, new FakeComViewer3D())
                .AsViewer3D();

            Assert.Throws<ArgumentNullException>(
                () => viewer.Translate(null!));

            Assert.Throws<ArgumentNullException>(
                () => viewer.Rotate(null!, 45.0));
        });
    }

    private sealed class FakePlainViewer : IComViewer
    {
        public bool FullScreen { get; set; }

        public void GetBackgroundColor(ref object[] color)
        {
        }

        public void PutBackgroundColor(ref object[] color)
        {
        }

        public int Width => 640;

        public int Height => 480;

        public void Update()
        {
        }

        public void Reframe()
        {
        }

        public void ZoomIn()
        {
        }

        public void ZoomOut()
        {
        }

        public void CaptureToFile(int format, ref string file)
        {
        }

        public IComCamera NewCamera() => new FakeComCamera();

        public void Activate()
        {
        }
    }
}
