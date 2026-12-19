using System.Reflection;
using System.Runtime.InteropServices;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the session and wrapper lifetime rules.
/// These tests never talk to CATIA. They use a managed stand in
/// for the COM object so that the lifetime rules can be checked
/// without a licensed CATIA installation.
/// </summary>
public class CatiaLifecycleTests
{
    private const int ServerUnavailable = unchecked((int)0x80004005);

    [Fact]
    public void Session_CanBeDisposedTwice()
    {
        StaTestRunner.Run(() =>
        {
            var session = new ComSession();

            session.Dispose();
            session.Dispose();
        });
    }

    [Fact]
    public void Session_RejectsAccessAfterDispose()
    {
        Assert.Throws<ObjectDisposedException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var reference = session.Track(new object());

                Assert.NotNull(reference.Value);

                session.Dispose();

                return reference.Value;
            }));
    }

    [Fact]
    public void Session_RejectsTrackingAfterDispose()
    {
        Assert.Throws<ObjectDisposedException>(() =>
            StaTestRunner.Run(() =>
            {
                var session = new ComSession();

                session.Dispose();

                session.Track(new object());

                return true;
            }));
    }

    [Fact]
    public void Session_RejectsAccessFromAnotherThread()
    {
        var session = CreateSessionOnStaThread();

        Assert.Throws<InvalidOperationException>(
            () => session.GetStatistics());

        Assert.Throws<InvalidOperationException>(
            () => session.Track(new object()));
    }

    [Fact]
    public void Wrapper_RejectsAccessAfterDispose()
    {
        Assert.Throws<ObjectDisposedException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var wrapper = new TestObject(
                    session,
                    new FakeAnyObject());

                Assert.Equal("Fake", wrapper.Name);

                session.Dispose();

                return wrapper.Name;
            }));
    }

    [Fact]
    public void Snapshot_StaysReadableAfterTheSessionEnds()
    {
        var snapshot = StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var wrapper = new TestObject(
                session,
                new FakeAnyObject());

            Assert.Equal("Fake", wrapper.Name);

            return new ProductTreeNode(
                "Root",
                "ROOT-PN",
                new[]
                {
                    new ProductTreeNode(
                        "Child",
                        "CHILD-PN",
                        Array.Empty<ProductTreeNode>()),
                });
        });

        Assert.Equal("Root", snapshot.Name);
        Assert.Equal("ROOT-PN", snapshot.PartNumber);
        Assert.False(snapshot.IsLeaf);
        Assert.Equal(1, snapshot.ChildCount);
        Assert.Equal("Child", snapshot.Children[0].Name);
    }

    [Fact]
    public void Snapshot_HoldsNoComObjects()
    {
        foreach (var type in new[]
        {
            typeof(ProductTreeNode),
            typeof(ProductTreeSummary),
        })
        {
            var fields = type.GetFields(
                BindingFlags.Instance
                | BindingFlags.Public
                | BindingFlags.NonPublic);

            foreach (var field in fields)
            {
                Assert.False(
                    typeof(IComAnyObject)
                        .IsAssignableFrom(field.FieldType));

                Assert.False(
                    typeof(IComReference)
                        .IsAssignableFrom(field.FieldType));
            }

            var properties = type.GetProperties();

            foreach (var property in properties)
            {
                Assert.False(
                    property.PropertyType.IsCOMObject,
                    $"{type.Name}.{property.Name} exposes a COM type.");
            }
        }
    }

    [Fact]
    public void Connect_OnAnMtaThread_ExplainsTheApartmentRequirement()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            Task.Run(() => CatiaApplication.Connect())
                .GetAwaiter()
                .GetResult());

        Assert.Contains("STA", exception.Message);
    }

    [Fact]
    public void ComFailure_KeepsTheHResult()
    {
        var exception = Assert.Throws<COMException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var wrapper = new TestObject(
                    session,
                    new FailingAnyObject());

                return wrapper.Name;
            }));

        Assert.Equal(ServerUnavailable, exception.HResult);
    }

    [Fact]
    public void ComFailure_KeepsTheOriginalException()
    {
        var inner = new InvalidOperationException("inner cause");

        var exception = Assert.Throws<COMException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var wrapper = new TestObject(
                    session,
                    new FailingAnyObject(inner));

                return wrapper.Name;
            }));

        Assert.Same(inner, exception.InnerException);
    }

    private static ComSession CreateSessionOnStaThread()
    {
        ComSession? session = null;

        StaTestRunner.Run(() =>
        {
            session = new ComSession();

            session.Track(new object());

            return true;
        });

        return session!;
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

        public object Parent =>
            throw new NotSupportedException();

        public string Name { get; set; } = "Fake";

        public object GetItem(ref string idName) =>
            throw new NotSupportedException();
    }

    private sealed class FailingAnyObject : IComAnyObject
    {
        private readonly Exception? _inner;

        internal FailingAnyObject(Exception? inner = null)
        {
            _inner = inner;
        }

        public IComApplication Application =>
            throw new NotSupportedException();

        public object Parent =>
            throw new NotSupportedException();

        public string Name
        {
            get
            {
                if (_inner is not null)
                {
                    throw new COMException(
                        "The server is not available.",
                        _inner);
                }

                throw new COMException(
                    "The server is not available.",
                    ServerUnavailable);
            }

            set => throw new NotSupportedException();
        }

        public object GetItem(ref string idName) =>
            throw new NotSupportedException();
    }
}
