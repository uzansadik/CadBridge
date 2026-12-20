using CadBridge.Catia.Interop;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Topology;
using CadBridge.Catia.UnitTests.Fakes;
using Xunit.Abstractions;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the topology wrappers against a managed stand in for the
/// CATIA shape collection. These tests never talk to CATIA.
/// </summary>
public class TopologyUnitTests
{
    private readonly ITestOutputHelper _output;

    public TopologyUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void ShapeCollection_ReturnsTheBoundaryOfALabel()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new ShapeCollection(session, new FakeComShapes());

            var boundary = shapes.GetBoundary("Face1");

            Assert.Equal("Face1", boundary.DisplayName);
        });
    }

    [Fact]
    public void ShapeCollection_RejectsAnEmptyLabel()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new ShapeCollection(session, new FakeComShapes());

            Assert.Throws<ArgumentNullException>(
                () => shapes.GetBoundary(null!));

            Assert.Throws<ArgumentException>(
                () => shapes.GetBoundary("  "));
        });
    }

    [Fact]
    public void Boundary_IsReadAsAPlanarFace()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new ShapeCollection(session, new FakeComShapes());

            var boundary = shapes.GetBoundary("Face1");

            var face = boundary.AsFace();

            Assert.NotNull(face);

            var planar = face!.AsPlanarFace();

            Assert.NotNull(planar);

            Assert.Equal(new[] { 10.0, 20.0, 30.0 }, planar.GetOrigin());
            Assert.Equal(new[] { 1.0, 0.0, 0.0 }, planar.GetFirstAxis());
            Assert.Equal(new[] { 0.0, 1.0, 0.0 }, planar.GetSecondAxis());
        });
    }

    [Fact]
    public void Boundary_OfAnotherKindIsNotAFace()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new ShapeCollection(session, new FakeComShapes());

            var boundary = shapes.GetBoundary("Face1");

            Assert.Null(boundary.AsEdge());
            Assert.Null(boundary.AsVertex());
        });
    }

    [Fact]
    public void HybridShapes_ReturnTheirBoundaryByLabel()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new HybridShapeCollection(
                session,
                new FakeComHybridShapes());

            var boundary = shapes.GetBoundary("Edge1");

            Assert.Equal("Edge1", boundary.DisplayName);
        });
    }

    [Fact]
    public void HybridShapes_RejectAnEmptyLabel()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new HybridShapeCollection(
                session,
                new FakeComHybridShapes());

            Assert.Throws<ArgumentNullException>(
                () => shapes.GetBoundary(null!));

            Assert.Throws<ArgumentException>(
                () => shapes.GetBoundary("  "));
        });
    }

    [Fact]
    public void Boundary_ComposesWithAnotherBoundary()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var shapes = new ShapeCollection(session, new FakeComShapes());

            var first = shapes.GetBoundary("Face1");
            var second = shapes.GetBoundary("Face2");

            var composed = first.ComposeWith(second);

            Assert.Equal("Face1", composed.DisplayName);
        });
    }
}
