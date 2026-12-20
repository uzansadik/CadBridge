using System.Runtime.ExceptionServices;
using CadBridge.Catia.Parts;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests that the part services of a part can be reached against a
/// live CATIA session. The test only reads.
/// </summary>
public class CatiaPartServicesAcquisitionTests
{
    private readonly ITestOutputHelper _output;

    public CatiaPartServicesAcquisitionTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void PartServices_AreReachedThroughTheNamedAccessor()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var part = FindOpenPart(application);

            Assert.NotNull(part);

            var services = part!.PartServices;

            Assert.NotNull(services);

            _output.WriteLine("The part services were acquired.");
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
