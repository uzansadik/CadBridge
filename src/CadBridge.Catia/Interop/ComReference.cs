namespace CadBridge.Catia.Interop;

internal sealed class ComReference : ITrackedReference
{
    private readonly ComSession _session;

    private readonly string _name;

    private object? _value;

    internal ComReference(
        ComSession session,
        object value,
        string name)
    {
        _session = session;
        _value = value;
        _name = name;
    }

    /// <summary>
    /// Gets the tracked COM object after the access checks.
    /// The caller casts the result to the interface it needs.
    /// One reference per COM object keeps the tracked reference count
    /// and the number of GC handles low.
    /// </summary>
    internal object Value
    {
        get
        {
            _session.VerifyAccess();

            return _value
                ?? throw new ObjectDisposedException(_name);
        }
    }

    void ITrackedReference.Clear()
    {
        _value = null;
    }
}
