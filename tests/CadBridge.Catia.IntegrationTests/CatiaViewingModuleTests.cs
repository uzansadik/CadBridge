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
