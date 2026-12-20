using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parts;
using CadBridge.Catia.UnitTests.Fakes;
using Xunit.Abstractions;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the part services against a managed stand in for the COM
/// object. These tests never talk to CATIA.
/// </summary>
public class PartServicesUnitTests
{
    private readonly ITestOutputHelper _output;

    public PartServicesUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void GetSubElements_PassesTheElementAndTheDimension()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var collection = new FakeComReferenceCollection(6);

            var services = new FakeComPartServices(collection);

            var element = new TestObject(session, new FakeAnyObject());

            var wrapper = new PartServices(session, services);

            var result = wrapper.GetSubElements(
                element,
                SubElementDimension.Face,
                true);

            Assert.Equal(6, result.Count);

            Assert.Same(element.RawCom, services.LastElement);

            Assert.Equal((int)SubElementDimension.Face, services.LastDimension);

            Assert.True(services.LastDuplicates);
        });
    }

    [Fact]
    public void GetSubElements_DefaultsToNoDuplicates()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var collection = new FakeComReferenceCollection(3);

            var services = new FakeComPartServices(collection);

            var element = new TestObject(session, new FakeAnyObject());

            var wrapper = new PartServices(session, services);

            wrapper.GetSubElements(element, SubElementDimension.Edge);

            Assert.Equal(3, services.Collection.Count);

            Assert.False(services.LastDuplicates);
        });
    }

    [Fact]
    public void GetSubElements_RejectsAMissingElement()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var services = new FakeComPartServices(
                new FakeComReferenceCollection(0));

            var wrapper = new PartServices(session, services);

            Assert.Throws<ArgumentNullException>(
                () => wrapper.GetSubElements(
                    null!,
                    SubElementDimension.Face));
        });
    }

    [Fact]
    public void GetNearSubElements_PassesBothElements()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var collection = new FakeComReferenceCollection(2);

            var services = new FakeComPartServices(collection);

            var element = new TestObject(session, new FakeAnyObject());
            var near = new TestObject(session, new FakeAnyObject());

            var wrapper = new PartServices(session, services);

            var result = wrapper.GetNearSubElements(
                element,
                SubElementDimension.Vertex,
                near);

            Assert.Equal(2, result.Count);

            Assert.Same(element.RawCom, services.LastElement);

            Assert.Same(near.RawCom, services.LastNearElement);
        });
    }

    [Fact]
    public void TheDimensionsCountFromZero()
    {
        Assert.Equal(0, (int)SubElementDimension.Vertex);
        Assert.Equal(1, (int)SubElementDimension.Edge);
        Assert.Equal(2, (int)SubElementDimension.Face);
    }

    private sealed class TestObject : CatiaObject
    {
        internal TestObject(ComSession session, IComAnyObject com)
            : base(session, com)
        {
        }
    }

    private sealed class FakeAnyObject : IComAnyObject
    {
        public IComApplication Application =>
            throw new NotSupportedException();

        public object Parent => throw new NotSupportedException();

        public string Name { get; set; } = "Fake";

        public object GetItem(ref string idName) =>
            throw new NotSupportedException();
    }
}
