namespace CadBridge.Catia.Interop;

internal sealed class ComSession : IDisposable
{
    private readonly Thread _ownerThread;

    private readonly List<WeakReference<IComReference>>
        _references = new();

    private int _compactAt = 256;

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

    internal ComReference<T> Track<T>(T value)
        where T : class
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(value);

        var reference = new ComReference<T>(
            this,
            value);

        _references.Add(
            new WeakReference<IComReference>(reference));

        if (_references.Count >= _compactAt)
        {
            CompactReferences();
        }

        return reference;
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
        _references.RemoveAll(
            reference => !reference.TryGetTarget(out _));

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