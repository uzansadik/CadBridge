using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parameters;

/// <summary>
/// Represents a collection of parameters.
/// </summary>
public sealed class ParameterCollection : CatiaCollection<Parameter>
{
    internal ParameterCollection(
        ComSession session,
        IComParameters com)
        : base(session, com, nameof(IComParameters))
    {
    }

    private IComParameters Com => View<IComParameters>();

    /// <summary>
    /// Gets a parameter by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Parameter Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Parameter(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a parameter by its one-based CATIA index.
    /// </summary>
    [IndexerName("ParameterAt")]
    public Parameter this[int index] => Item(index);
}
