using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Tests the session lifetime rules against a running CATIA session.
/// These tests need a licensed CATIA V5 installation with an open
/// CATProduct document. The test run fails with a clear message when
/// the precondition is not met, because xunit v2 cannot skip a test
/// at runtime.
/// </summary>
public class CatiaSessionIntegrationTests
{
    private const string NoAssemblyMessage =
        "This integration test needs an open CATProduct document.";

    [Fact]
    public void Connect_ExposesTheRunningApplication()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Assert.NotEmpty(application.Caption);
            Assert.True(application.Documents.Count > 0);
        });
    }

    [Fact]
    public void TwoSessions_StayIndependentAfterOneIsDisposed()
    {
        RunOnStaThread(() =>
        {
            using var first = CatiaApplication.Connect();
            using var second = CatiaApplication.Connect();

            var firstDocument = first.ActiveDocument;
            var secondDocument = second.ActiveDocument;

            Assert.Equal(firstDocument.Name, secondDocument.Name);

            first.Dispose();

            Assert.NotEmpty(second.Caption);
            Assert.True(second.Documents.Count > 0);
            Assert.Equal(
                secondDocument.Name,
                second.ActiveDocument.Name);

            Assert.Throws<ObjectDisposedException>(
                () => _ = firstDocument.Name);
        });
    }

    [Fact]
    public void DisposedSession_RejectsDocumentProductAndCollectionAccess()
    {
        RunOnStaThread(() =>
        {
            var application = CatiaApplication.Connect();

            var document = application.ActiveDocument;

            RequireAssembly(document);

            var productDocument = document.AsProductDocument();

            var product = productDocument.Product;

            var products = product.Products;

            var documents = application.Documents;

            Assert.NotEmpty(product.Name);
            Assert.True(products.Count > 0);
            Assert.True(documents.Count > 0);

            application.Dispose();

            Assert.Throws<ObjectDisposedException>(
                () => _ = document.Name);

            Assert.Throws<ObjectDisposedException>(
                () => _ = product.Name);

            Assert.Throws<ObjectDisposedException>(
                () => _ = products.Count);

            Assert.Throws<ObjectDisposedException>(
                () => _ = documents.Count);
        });
    }

    [Fact]
    public void Snapshot_StaysReadableAfterTheSessionEnds()
    {
        RunOnStaThread(() =>
        {
            ProductTreeNode snapshot;

            using (var application = CatiaApplication.Connect())
            {
                var document = application.ActiveDocument;

                RequireAssembly(document);

                snapshot = document
                    .AsProductDocument()
                    .GetTree();
            }

            Assert.NotEmpty(snapshot.PartNumber);
            Assert.True(snapshot.ChildCount > 0);
            Assert.False(snapshot.IsLeaf);

            var summary = snapshot.Summarize();

            Assert.True(summary.TotalNodeCount > 0);
            Assert.Equal(
                summary.TotalNodeCount,
                summary.LeafNodeCount + summary.BranchNodeCount);
            Assert.NotEmpty(summary.Signature);
        });
    }

    [Fact]
    public void Sessions_RejectAccessFromAnotherThread()
    {
        CatiaApplication? application = null;

        var ready = new ManualResetEventSlim();
        var stop = new ManualResetEventSlim();

        var thread = new Thread(() =>
        {
            application = CatiaApplication.Connect();

            ready.Set();

            stop.Wait();

            application.Dispose();
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();

        try
        {
            Assert.True(ready.Wait(TimeSpan.FromSeconds(30)));

            Assert.Throws<InvalidOperationException>(
                () => _ = application!.Caption);
        }
        finally
        {
            stop.Set();

            thread.Join(TimeSpan.FromSeconds(30));
        }
    }

    [Fact]
    public void AnIndexBelowOne_IsRejectedByTheSdk()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => _ = application.Documents.Item(0));
        });
    }

    [Fact]
    public void AnOutOfRangeIndex_KeepsTheComHResult()
    {
        RunOnStaThread(() =>
        {
            using var application = CatiaApplication.Connect();

            var exception = Assert.ThrowsAny<COMException>(
                () => _ = application.Documents.Item(999999));

            Assert.NotEqual(0, exception.HResult);
        });
    }

    private static void RequireAssembly(Document document)
    {
        if (!document.IsAssemblyDocument())
        {
            throw new InvalidOperationException(NoAssemblyMessage);
        }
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
