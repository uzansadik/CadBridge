using System.Runtime.ExceptionServices;
using CadBridge.Catia.Interop;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the reference tracking counters of the session.
/// These tests never touch CATIA.
/// </summary>
public class ComSessionStatisticsTests
{
    [Fact]
    public void Track_CountsEveryTrackedReference()
    {
        var statistics = RunOnStaThread(() =>
        {
            using var session = new ComSession();

            var references = new List<ComReference<object>>();

            for (int index = 0; index < 5; index++)
            {
                references.Add(session.Track(new object()));
            }

            return session.GetStatistics();
        });

        Assert.Equal(5, statistics.TotalTrackedCount);
        Assert.Equal(5, statistics.TrackedReferenceCount);
        Assert.Equal(5, statistics.LiveReferenceCount);
        Assert.Equal(0, statistics.DeadReferenceCount);
        Assert.Equal(0, statistics.RemovedReferenceCount);
        Assert.False(statistics.IsDisposed);
    }

    [Fact]
    public void GetStatistics_ReportsADisposedSession()
    {
        var statistics = RunOnStaThread(() =>
        {
            var session = new ComSession();

            session.Dispose();

            return session.GetStatistics();
        });

        Assert.True(statistics.IsDisposed);
        Assert.Equal(0, statistics.TrackedReferenceCount);
    }

    [Fact]
    public void CompactReferences_RemovesCollectedReferences()
    {
        var statistics = RunOnStaThread(() =>
        {
            using var session = new ComSession();

            CreateTemporaryReferences(session, 300);

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var alive = new List<ComReference<object>>();

            for (int index = 0; index < 400; index++)
            {
                alive.Add(session.Track(new object()));
            }

            GC.KeepAlive(alive);

            return session.GetStatistics();
        });

        Assert.True(statistics.CompactionCount > 0);
        Assert.True(statistics.RemovedReferenceCount > 0);
        Assert.Equal(0, statistics.DeadReferenceCount);
    }

    [Fact]
    public void GetStatistics_RejectsAccessFromAnotherThread()
    {
        ComSession? session = null;

        var thread = new Thread(() =>
        {
            session = new ComSession();

            session.Track(new object());
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join();

        Assert.Throws<InvalidOperationException>(
            () => session!.GetStatistics());
    }

    private static void CreateTemporaryReferences(
        ComSession session,
        int count)
    {
        for (int index = 0; index < count; index++)
        {
            session.Track(new object());
        }
    }

    private static T RunOnStaThread<T>(Func<T> action)
    {
        T result = default!;

        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                result = action();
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

        return result;
    }
}
