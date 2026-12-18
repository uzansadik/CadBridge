using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Represents a CATIA automation object.
/// </summary>
public abstract class CatiaObject
{
    private readonly ComReference _reference;

    internal ComSession Session { get; }

    internal CatiaObject(
        ComSession session,
        object com,
        string name = "COM object")
    {
        Session = session;

        _reference = session.Track(com, name);
    }

    /// <summary>
    /// Gets the name of the CATIA object.
    /// </summary>
    public string Name =>
        ((IComAnyObject)_reference.Value).Name;

    /// <summary>
    /// Gets diagnostic counters of the session that owns this object.
    /// </summary>
    public CatiaSessionStatistics SessionStatistics =>
        Session.GetStatistics();

    /// <summary>
    /// Returns the tracked COM object through another interface view.
    /// The cast resolves through the runtime interface cache,
    /// so no extra tracked reference is needed.
    /// </summary>
    /// <typeparam name="TView">The COM interface to use.</typeparam>
    protected TView View<TView>()
        where TView : class
    {
        return (TView)_reference.Value;
    }
}
