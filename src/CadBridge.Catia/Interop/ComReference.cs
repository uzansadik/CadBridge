namespace CadBridge.Catia.Interop;

internal sealed class ComReference<T> : IComReference
    where T : class
{
    private readonly ComSession _session;

    private T? _value;

    internal ComReference(
        ComSession session,
        T value)
    {
        _session = session;
        _value = value;
    }

    internal T Value
    {
        get
        {
            _session.VerifyAccess();

            return _value
                ?? throw new ObjectDisposedException(
                    typeof(T).Name);
        }
    }

    void IComReference.Clear()
    {
        _value = null;
    }
}