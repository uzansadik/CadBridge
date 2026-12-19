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

    /// <summary>
    /// Gets the underlying COM object. It is used by the services
    /// that take a CATIA object as an argument.
    /// </summary>
    internal object RawCom => _reference.Value;

    internal CatiaObject(
        ComSession session,
        object com,
        string name = "COM object")
    {
        Session = session;

        _reference = session.Track(com, name);
    }

    /// <summary>
    /// Gets or sets the name of the CATIA object.
    /// For a product this is the instance name.
    /// </summary>
    public string Name
    {
        get => ((IComAnyObject)_reference.Value).Name;
        set => ((IComAnyObject)_reference.Value).Name = value;
    }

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

    /// <summary>
    /// Returns the tracked COM object as another interface view.
    /// It is used when a property of one interface takes an object
    /// that is wrapped by another wrapper.
    /// </summary>
    /// <typeparam name="TView">The COM interface to use.</typeparam>
    internal TView RawComAs<TView>()
        where TView : class
    {
        return (TView)_reference.Value;
    }
}
