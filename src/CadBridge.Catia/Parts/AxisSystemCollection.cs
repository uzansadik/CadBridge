using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of axis systems of a part.
/// </summary>
public sealed class AxisSystemCollection : CatiaCollection<AxisSystem>
{
    internal AxisSystemCollection(
        ComSession session,
        IComAxisSystems com)
        : base(session, com, nameof(IComAxisSystems))
    {
    }

    private IComAxisSystems Com => View<IComAxisSystems>();

    /// <summary>
    /// Gets an axis system by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override AxisSystem Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new AxisSystem(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Adds a new axis system to the part.
    /// </summary>
    public AxisSystem Add()
    {
        return new AxisSystem(Session, Com.Add());
    }

    /// <summary>
    /// Gets an axis system by its one-based CATIA index.
    /// </summary>
    [IndexerName("AxisSystemAt")]
    public AxisSystem this[int index] => Item(index);
}
