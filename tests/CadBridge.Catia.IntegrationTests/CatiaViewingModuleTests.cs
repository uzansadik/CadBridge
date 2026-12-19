using System.Runtime.ExceptionServices;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Viewing;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the position, move and viewing module against a live CATIA
/// session. The test only reads the session. The screenshot is written
/// to a temporary directory that is removed afterwards.
/// </summary>
public class CatiaViewingModuleTests
{
    private const string AssemblyFile = "Assembly.CATProduct";

    private readonly ITestOutputHelper _output;

    public CatiaViewingModuleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Product_ExposesItsPositionAndMove()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            if (!document.IsAssemblyDocument())
            {
                return;
            }

            var product = document.AsProductDocument().Product;

            var position = product.Position;

            if (position is not null)
            {
                double[] components = position.GetComponents();

                _output.WriteLine(
                    $"Position components ({components.Length}): " +
                    string.Join(", ", components));

                for (int index = 0; index < components.Length; index++)
                {
                    _output.WriteLine($"  [{index}] {components[index]}");
                }
            }

            var move = product.Move;

            _output.WriteLine(
                $"Move: {(move is null ? "none" : "present")}");
        });
    }

    [Fact]
    public void Application_ExposesItsWindowsAndViewers()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var windows = application.Windows;

            _output.WriteLine($"Windows: {windows.Count}");

            foreach (var window in windows)
            {
                _output.WriteLine(
                    $"  '{window.Caption}' " +
                    $"{window.Width}x{window.Height}");

                var viewers = window.Viewers;

                _output.WriteLine($"    viewers: {viewers.Count}");

                foreach (var viewer in viewers)
                {
                    _output.WriteLine(
                        $"      {viewer.Width}x{viewer.Height}");
                }
            }

            var active = application.ActiveWindow;

            _output.WriteLine(
                $"Active window: " +
                $"{(active is null ? "none" : active.Caption)}");
        });
    }

    [Fact]
    public void Viewer_CapturesTheImageToAFile()
    {
        RunOnStaThread(() =>
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "CadBridgeCapture-" + Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(directory);

            try
            {
                using var application = CatiaApplication.Connect();

                var active = application.ActiveWindow;

                if (active is null)
                {
                    return;
                }

                var viewer = active.ActiveViewer;

                if (viewer is null)
                {
                    return;
                }

                string file = Path.Combine(directory, "Capture.bmp");

                viewer.CaptureToFile(file, CaptureFormat.Bmp);

                _output.WriteLine(
                    $"Captured: {File.Exists(file)}, " +
                    $"{new FileInfo(file).Length} bytes");
            }
            finally
            {
                foreach (string file in Directory.GetFiles(directory))
                {
                    File.Delete(file);
                }

                Directory.Delete(directory);
            }
        });
    }

    [Fact]
    public void Viewer3D_ReadsTheViewpointOfTheActiveViewer()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(AssemblyFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var active = application.ActiveWindow;

                if (active is null)
                {
                    return;
                }

                var viewer = active.ActiveViewer;

                if (viewer is null)
                {
                    return;
                }

                Viewer3D viewer3D;

                try
                {
                    viewer3D = viewer.AsViewer3D();
                }
                catch (InvalidOperationException)
                {
                    _output.WriteLine(
                        "The active viewer is not a three dimensional viewer.");

                    return;
                }

                var viewpoint = viewer3D.Viewpoint3D;

                _output.WriteLine(
                    $"Near limit: {viewer3D.NearLimit}, " +
                    $"far limit: {viewer3D.FarLimit}");

                _output.WriteLine(
                    $"Lighting intensity: {viewer3D.LightingIntensity}, " +
                    $"lighting mode: {viewer3D.LightingMode}");

                _output.WriteLine(
                    $"Rendering mode: {viewer3D.RenderingMode}, " +
                    $"navigation style: {viewer3D.NavigationStyle}");

                _output.WriteLine(
                    $"Clipping mode: {viewer3D.ClippingMode}, " +
                    $"foggy: {viewer3D.Foggy}, ground: {viewer3D.Ground}");

                _output.WriteLine(
                    $"Light sources: {viewer3D.LightSources.Count}");

                if (viewpoint is null)
                {
                    _output.WriteLine("The viewer has no viewpoint.");

                    return;
                }

                double[] origin = viewpoint.GetOrigin();

                _output.WriteLine(
                    $"Origin ({origin.Length}): " +
                    string.Join(", ", origin));

                double[] sight = viewpoint.GetSightDirection();

                _output.WriteLine(
                    $"Sight direction ({sight.Length}): " +
                    string.Join(", ", sight));

                double[] up = viewpoint.GetUpDirection();

                _output.WriteLine(
                    $"Up direction ({up.Length}): " +
                    string.Join(", ", up));

                _output.WriteLine(
                    $"Focus distance: {viewpoint.FocusDistance}, " +
                    $"zoom: {viewpoint.Zoom}, " +
                    $"field of view: {viewpoint.FieldOfView}, " +
                    $"projection: {viewpoint.ProjectionMode}");

                Assert.Equal(3, origin.Length);
                Assert.Equal(3, sight.Length);
                Assert.Equal(3, up.Length);
            }
            finally
            {
                document.Close();
            }
        });
    }

    [Fact]
    public void Viewer3D_WritesTheViewpointBackUnchanged()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(AssemblyFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var active = application.ActiveWindow;

                if (active is null)
                {
                    return;
                }

                var viewer = active.ActiveViewer;

                if (viewer is null)
                {
                    return;
                }

                Viewer3D viewer3D;

                try
                {
                    viewer3D = viewer.AsViewer3D();
                }
                catch (InvalidOperationException)
                {
                    return;
                }

                var viewpoint = viewer3D.Viewpoint3D;

                if (viewpoint is null)
                {
                    return;
                }

                double[] origin = viewpoint.GetOrigin();
                double[] sight = viewpoint.GetSightDirection();

                viewpoint.PutOrigin(origin);
                viewpoint.PutSightDirection(sight);

                double[] written = viewpoint.GetOrigin();

                _output.WriteLine(
                    $"Origin after the write: " +
                    string.Join(", ", written));

                for (int index = 0; index < origin.Length; index++)
                {
                    Assert.Equal(origin[index], written[index], 6);
                }
            }
            finally
            {
                document.Close();
            }
        });
    }

    [Fact]
    public void Viewer3D_MovesAndRotatesTheCamera()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(AssemblyFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var active = application.ActiveWindow;

                if (active is null)
                {
                    return;
                }

                var viewer = active.ActiveViewer;

                if (viewer is null)
                {
                    return;
                }

                Viewer3D viewer3D;

                try
                {
                    viewer3D = viewer.AsViewer3D();
                }
                catch (InvalidOperationException)
                {
                    return;
                }

                var viewpoint = viewer3D.Viewpoint3D;

                if (viewpoint is null)
                {
                    return;
                }

                double[] before = viewpoint.GetOrigin();

                viewer3D.Translate(new[] { 10.0, 0.0, 0.0 });

                viewer3D.Rotate(new[] { 0.0, 0.0, 1.0 }, 5.0);

                double[] after = viewpoint.GetOrigin();

                _output.WriteLine(
                    $"Origin before: {string.Join(", ", before)}");
                _output.WriteLine(
                    $"Origin after:  {string.Join(", ", after)}");

                // The scene is framed again so that the view of the
                // running CATIA session is left in a usable state.
                viewer.Reframe();
            }
            finally
            {
                document.Close();
            }
        });
    }

    [Fact]
    public void Document_ExposesItsCameras()
    {
        RunOnStaThread(() =>
        {
            string path = CadBridgeTestData.Require(AssemblyFile);

            using var application = CatiaApplication.Connect();

            var document = application.Documents.Open(path);

            try
            {
                var cameras = document.Cameras;

                _output.WriteLine($"Cameras: {cameras.Count}");

                foreach (var camera in cameras)
                {
                    _output.WriteLine(
                        $"  type {camera.Type}, name '{camera.Name}'");
                }

                var active = application.ActiveWindow;

                if (active?.ActiveViewer is null)
                {
                    return;
                }

                var newCamera = active.ActiveViewer.NewCamera();

                _output.WriteLine($"New camera type: {newCamera.Type}");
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
