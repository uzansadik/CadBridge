using System.Runtime.InteropServices;
using CadBridge.Catia.Exceptions;
using CadBridge.Catia.Interop;
using CadBridge.Catia.UnitTests.Fakes;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the failure scenarios of a session: a missing active document,
/// a closed document and a lost connection.
/// The interruption is simulated with a managed stand in for the COM
/// object, so the user session is never touched.
/// </summary>
public class ComFailureScenarioTests
{
    private const int RpcDisconnected = unchecked((int)0x80010108);

    private const int RpcServerCallFailed = unchecked((int)0x80010020);

    [Fact]
    public void ActiveDocument_WithoutAnOpenDocument_ThrowsAClearError()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var application = CatiaApplication.Create(
                    session,
                    new FakeComApplication(activeDocument: null));

                return application.ActiveDocument;
            }));

        Assert.Equal(
            "There is no active CATIA document.",
            exception.Message);
    }

    [Fact]
    public void Documents_WithoutADocumentCollection_ThrowsAClearError()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var application = CatiaApplication.Create(
                    session,
                    new FakeComApplication());

                return application.Documents;
            }));

        Assert.Equal(
            "CATIA did not return a document collection.",
            exception.Message);
    }

    [Fact]
    public void ClosedDocument_KeepsTheHResult()
    {
        var exception = Assert.ThrowsAny<COMException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var document = new FakeComDocument();

                var application = CatiaApplication.Create(
                    session,
                    new FakeComApplication(document));

                var wrapper = application.ActiveDocument;

                wrapper.Close();

                return wrapper.Name;
            }));

        Assert.Equal(RpcDisconnected, exception.HResult);
    }

    [Fact]
    public void ConnectionLoss_KeepsTheHResultAndTheOriginalException()
    {
        var cause = new TimeoutException(
            "The CATIA process did not answer in time.");

        var exception = Assert.ThrowsAny<COMException>(() =>
            StaTestRunner.Run(() =>
            {
                using var session = new ComSession();

                var document = new FakeComDocument();

                document.Fail(new FakeComException(
                    "The server is not available.",
                    RpcServerCallFailed,
                    cause));

                var application = CatiaApplication.Create(
                    session,
                    new FakeComApplication(document));

                return application.ActiveDocument.Name;
            }));

        Assert.Equal(RpcServerCallFailed, exception.HResult);
        Assert.Same(cause, exception.InnerException);
    }

    [Fact]
    public void AFailingObject_DoesNotBreakTheRestOfTheSession()
    {
        StaTestRunner.Run(() =>
        {
            using var session = new ComSession();

            var document = new FakeComDocument();

            var application = CatiaApplication.Create(
                session,
                new FakeComApplication(document));

            document.Fail(new COMException(
                "The server is not available.",
                RpcServerCallFailed));

            Assert.Throws<COMException>(
                () => _ = application.ActiveDocument.Name);

            Assert.Equal("CATIA V5 (fake)", application.Caption);
        });
    }

    [Fact]
    public void ConnectionError_KeepsTheOriginalException()
    {
        var cause = new COMException(
            "The server is not available.",
            RpcServerCallFailed);

        var exception = new CatiaConnectionException(
            "Could not connect to CATIA.",
            cause);

        Assert.Same(cause, exception.InnerException);
        Assert.Equal(
            RpcServerCallFailed,
            exception.InnerException!.HResult);
    }

    [Fact]
    public void Session_CanBeDisposedAfterAComFailure()
    {
        StaTestRunner.Run(() =>
        {
            var session = new ComSession();

            var document = new FakeComDocument();

            var application = CatiaApplication.Create(
                session,
                new FakeComApplication(document));

            document.Fail(new COMException(
                "The server is not available.",
                RpcServerCallFailed));

            Assert.Throws<COMException>(
                () => _ = application.ActiveDocument.Name);

            session.Dispose();

            Assert.True(session.GetStatistics().IsDisposed);

            Assert.Throws<ObjectDisposedException>(
                () => _ = application.Caption);
        });
    }
}
