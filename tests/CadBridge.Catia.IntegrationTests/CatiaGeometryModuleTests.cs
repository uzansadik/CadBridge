using System.Runtime.ExceptionServices;
using CadBridge.Catia.Documents;
using Xunit.Abstractions;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the geometry module against a CATIA part document.
/// The tests only read the session, they never modify a document.
/// </summary>
public class CatiaGeometryModuleTests
{
    private readonly ITestOutputHelper _output;

    public CatiaGeometryModuleTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Part_ExposesItsShapesSketchesAndConstraints()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Document? part = FindOpenPart(application);

            Assert.NotNull(part);

            var partObject = part!.AsPartDocument().Part;

            _output.WriteLine($"Density: {partObject.Density}");

            var partConstraints = partObject.Constraints;

            _output.WriteLine(
                $"Part constraints: {partConstraints.Count} " +
                $"(broken: {partConstraints.BrokenConstraintsCount})");

            foreach (var constraint in partConstraints)
            {
                _output.WriteLine(
                    $"  {constraint.Name} type {constraint.Type} " +
                    $"status {constraint.Status} " +
                    $"mode {constraint.Mode}");
            }

            foreach (var body in partObject.Bodies)
            {
                _output.WriteLine(
                    $"Body {body.Name}: shapes {body.Shapes.Count}, " +
                    $"sketches {body.Sketches.Count}");

                foreach (var shape in body.Shapes)
                {
                    _output.WriteLine($"  shape {shape.Name}");
                }

                foreach (var sketch in body.Sketches)
                {
                    ReadSketch(sketch);
                }
            }

            foreach (var axisSystem in partObject.AxisSystems)
            {
                double[] origin = axisSystem.GetOrigin();

                _output.WriteLine(
                    $"Axis system {axisSystem.Name} " +
                    $"(current: {axisSystem.IsCurrent})");

                _output.WriteLine(
                    $"  origin: {origin[0]}, {origin[1]}, {origin[2]}");

                (double[] x, double[] y) = axisSystem.GetVectors();

                _output.WriteLine(
                    $"  vector X: {x[0]}, {x[1]}, {x[2]}");
                _output.WriteLine(
                    $"  vector Y: {y[0]}, {y[1]}, {y[2]}");

                double[] xAxis = axisSystem.GetXAxis();

                _output.WriteLine(
                    $"  axis X: {xAxis[0]}, {xAxis[1]}, {xAxis[2]}");
            }

            var origin2 = partObject.OriginElements;

            _output.WriteLine(
                $"Origin elements: " +
                $"XY {origin2.PlaneXY?.Name}, " +
                $"YZ {origin2.PlaneYZ?.Name}, " +
                $"ZX {origin2.PlaneZX?.Name}");
        });
    }

    private void ReadSketch(CadBridge.Catia.Sketches.Sketch sketch)
    {
        _output.WriteLine(
            $"  sketch {sketch.Name}: " +
            $"elements {sketch.GeometricElements.Count}, " +
            $"constraints {sketch.Constraints.Count}");

        double[] axis = sketch.GetAbsoluteAxisData();

        _output.WriteLine(
            $"    absolute axis: {axis[0]}, {axis[1]}, {axis[2]}");

        foreach (var element in sketch.GeometricElements)
        {
            _output.WriteLine(
                $"    element {element.Name} type {element.GeometricType}");

            if (element.AsPoint2D() is { } point)
            {
                double[] coordinates = point.GetCoordinates();

                _output.WriteLine(
                    $"      coordinates " +
                    $"{coordinates[0]}, {coordinates[1]}, {coordinates[2]}");
            }

            if (element.AsLine2D() is { } line)
            {
                double[] origin = line.GetOrigin();
                double[] direction = line.GetDirection();

                _output.WriteLine(
                    $"      origin {origin[0]}, {origin[1]}, {origin[2]} " +
                    $"direction {direction[0]}, {direction[1]}, {direction[2]}");
            }

            if (element.AsCircle2D() is { } circle)
            {
                double[] center = circle.GetCenter();

                _output.WriteLine(
                    $"      center {center[0]}, {center[1]}, {center[2]} " +
                    $"radius {circle.Radius}");
            }
        }

        foreach (var constraint in sketch.Constraints)
        {
            _output.WriteLine(
                $"    constraint {constraint.Name} type {constraint.Type} " +
                $"status {constraint.Status}");
        }
    }

    private static Document? FindOpenPart(
        Catia.CatiaApplication application)
    {
        foreach (var document in application.Documents)
        {
            if (string.Equals(
                document.DocumentType,
                "CATPart",
                StringComparison.OrdinalIgnoreCase))
            {
                return document;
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
