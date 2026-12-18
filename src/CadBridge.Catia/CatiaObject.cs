using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Represents a CATIA automation object.
/// </summary>
public abstract class CatiaObject
{
    private readonly ComReference<IComAnyObject>
        _reference;

    internal ComSession Session { get; }

    internal CatiaObject(
        ComSession session,
        IComAnyObject com)
    {
        Session = session;
        _reference = session.Track(com);
    }

    /// <summary>
    /// Gets the name of the CATIA object.
    /// </summary>
    public string Name => _reference.Value.Name;

    /// <summary>
    /// Gets diagnostic counters of the session that owns this object.
    /// </summary>
    public CatiaSessionStatistics SessionStatistics =>
        Session.GetStatistics();
}