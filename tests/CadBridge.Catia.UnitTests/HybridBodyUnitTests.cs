using CadBridge.Catia.Interop;
using CadBridge.Catia.Parts;
using CadBridge.Catia.UnitTests.Fakes;
using Xunit.Abstractions;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the hybrid body wrapper against a managed stand in for the
/// COM object. These tests never talk to CATIA.
/// </summary>
public class HybridBodyUnitTests
{
    private readonly ITestOutputHelper _output;

    public HybridBodyUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void TheHybridBody_HoldsItsSketches()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var body = new HybridBody(session, new FakeComHybridBody());

            var sketches = body.HybridSketches;

            Assert.Equal(1, sketches.Count);
            Assert.Equal("Sketch.1", sketches.Item(1).Name);
        });
    }

    [Fact]
    public void TheHybridSketches_ReturnTheirBoundaryByLabel()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var body = new HybridBody(session, new FakeComHybridBody());

            var boundary = body.HybridSketches.GetBoundary("Line.1");

            Assert.Equal("Line.1", boundary.DisplayName);
        });
    }
}
