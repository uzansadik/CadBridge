using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parameters;

/// <summary>
/// Represents a set of parameters of a part.
/// </summary>
public sealed class ParameterSet : CatiaObject
{
    internal ParameterSet(
        ComSession session,
        IComParameterSet com)
        : base(session, com, nameof(IComParameterSet))
    {
    }

    private IComParameterSet Com => View<IComParameterSet>();

    /// <summary>
    /// Gets all parameters of the set, including the inherited ones.
    /// </summary>
    public ParameterCollection AllParameters =>
        new ParameterCollection(Session, Com.AllParameters);
}
