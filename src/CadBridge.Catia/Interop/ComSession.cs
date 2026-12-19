namespace CadBridge.Catia.Interop;

internal sealed class ComSession : IDisposable
{
    private readonly Thread _ownerThread;

    private readonly List<WeakReference<ITrackedReference>>
        _references = new();

    private int _compactAt = 256;

    private int _totalTrackedCount;

    private int _compactionCount;

    private int _removedReferenceCount;

    private bool _disposed;

    internal ComSession()
    {
        _ownerThread = Thread.CurrentThread;

        if (_ownerThread.GetApartmentState()
            != ApartmentState.STA)
        {
            throw new InvalidOperationException(
                "CATIA sessions must be created on an STA thread.");
        }
    }

    internal void VerifyAccess()
    {
        VerifyThread();

        if (_disposed)
        {
            throw new ObjectDisposedException(
                nameof(ComSession));
        }
    }

    internal ComReference Track(
        object value,
        string name = "COM object")
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(value);

        var reference = new ComReference(
            this,
            value,
            name);

        _references.Add(
            new WeakReference<ITrackedReference>(reference));

        _totalTrackedCount++;

        if (_references.Count >= _compactAt)
        {
            CompactReferences();
        }

        return reference;
    }

    internal CatiaSessionStatistics GetStatistics()
    {
        VerifyThread();

        int live = 0;
        int dead = 0;

        foreach (var weakReference in _references)
        {
            if (weakReference.TryGetTarget(out _))
            {
                live++;
            }
            else
            {
                dead++;
            }
        }

        return new CatiaSessionStatistics
        {
            TrackedReferenceCount = _references.Count,
            TotalTrackedCount = _totalTrackedCount,
            LiveReferenceCount = live,
            DeadReferenceCount = dead,
            CompactionCount = _compactionCount,
            RemovedReferenceCount = _removedReferenceCount,
            IsDisposed = _disposed,
        };
    }

    private void VerifyThread()
    {
        if (!ReferenceEquals(
            Thread.CurrentThread,
            _ownerThread))
        {
            throw new InvalidOperationException(
                "CATIA COM objects must be accessed " +
                "from their owning STA thread.");
        }
    }

    private void CompactReferences()
    {
        int before = _references.Count;

        _references.RemoveAll(
            reference => !reference.TryGetTarget(out _));

        _removedReferenceCount += before - _references.Count;

        _compactionCount++;

        _compactAt = Math.Max(
            256,
            _references.Count * 2);
    }

    public void Dispose()
    {
        VerifyThread();

        if (_disposed)
        {
            return;
        }

        _disposed = true;

        foreach (var weakReference in _references)
        {
            if (weakReference.TryGetTarget(
                out var reference))
            {
                reference.Clear();
            }
        }

        _references.Clear();
    }
}
