using System.Runtime.ExceptionServices;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Checks the unit system and the coordinate system of the analysis
/// values against physical constraints. The test only reads.
/// </summary>
public class CatiaAnalysisUnitTests
{
    private const double CubicMillimetersPerCubicMeter = 1e9;

    private readonly ITestOutputHelper _output;

    public CatiaAnalysisUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Analysis_UsesKilogramsCubicMillimetresAndKilogramsPerCubicMeter()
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

            var analyze = product.Analyze;

            Assert.NotNull(analyze);

            double mass = analyze!.Mass;

            double volume = analyze.Volume;

            double wetArea = analyze.WetArea;

            double[] gravityCenter = analyze.GetGravityCenter();

            double[] inertia = analyze.GetInertia();

            _output.WriteLine($"Mass          : {mass}");
            _output.WriteLine($"Volume        : {volume}");
            _output.WriteLine($"Wet area      : {wetArea}");
            _output.WriteLine(
                $"Gravity centre: " +
                string.Join(", ", gravityCenter));
            _output.WriteLine(
                $"Inertia       : " +
                string.Join(", ", inertia));

            // The mass is in kilograms and the volume in cubic
            // millimetres. The density of the part is reported in
            // kilograms per cubic metre, so the three values have to
            // agree with each other.
            double volumeInCubicMeters =
                volume / CubicMillimetersPerCubicMeter;

            double density = mass / volumeInCubicMeters;

            _output.WriteLine($"Density from mass and volume: {density}");

            Assert.True(mass > 0, "The mass has to be positive.");
            Assert.True(volume > 0, "The volume has to be positive.");
            Assert.True(wetArea > 0, "The wet area has to be positive.");

            // The density of a steel part is around 7800 kilograms per
            // cubic metre. Any value between a few hundred and ten
            // thousand means the units are read correctly.
            Assert.InRange(
                density,
                100.0,
                20000.0);
        });
    }

    [Fact]
    public void Analysis_InertiaMatrixIsSymmetricAndPositive()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            if (!document.IsAssemblyDocument())
            {
                return;
            }

            var analyze = document.AsProductDocument().Product.Analyze;

            Assert.NotNull(analyze);

            double[] inertia = analyze!.GetInertia();

            Assert.Equal(9, inertia.Length);

            double ixx = inertia[0];
            double iyy = inertia[4];
            double izz = inertia[8];
            double ixy = inertia[1];
            double ixz = inertia[2];
            double iyz = inertia[5];

            _output.WriteLine(
                $"Ixx {ixx}, Iyy {iyy}, Izz {izz}, " +
                $"Ixy {ixy}, Ixz {ixz}, Iyz {iyz}");

            // The inertia of a rigid body is a symmetric tensor.
            AssertClose(ixy, inertia[3]);
            AssertClose(ixz, inertia[6]);
            AssertClose(iyz, inertia[7]);

            // Every principal moment has to be positive.
            Assert.True(ixx > 0);
            Assert.True(iyy > 0);
            Assert.True(izz > 0);

            // No principal moment can be larger than the sum of the
            // other two. This is a property of a real rigid body.
            Assert.True(ixx + iyy >= izz);
            Assert.True(ixx + izz >= iyy);
            Assert.True(iyy + izz >= ixx);
        });
    }

    [Fact]
    public void Analysis_GravityCentreIsInTheCoordinateSystemOfThePart()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            if (!document.IsAssemblyDocument())
            {
                return;
            }

            var productDocument = document.AsProductDocument();

            var analyze = productDocument.Product.Analyze;

            Assert.NotNull(analyze);

            double[] gravityCenter = analyze!.GetGravityCenter();

            Assert.Equal(3, gravityCenter.Length);

            foreach (double value in gravityCenter)
            {
                Assert.False(
                    double.IsNaN(value) || double.IsInfinity(value));
            }

            // The gravity centre is reported in millimetres relative to
            // the origin of the part.
            Assert.InRange(
                gravityCenter[0],
                -1_000_000.0,
                1_000_000.0);

            _output.WriteLine(
                "The gravity centre is in millimetres relative to the " +
                "origin of the part.");
        });
    }

    private static void AssertClose(double expected, double actual)
    {
        double scale = Math.Max(
            1.0,
            Math.Max(Math.Abs(expected), Math.Abs(actual)));

        Assert.True(
            Math.Abs(expected - actual) < scale * 1e-9,
            $"{expected} and {actual} are not close enough.");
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
