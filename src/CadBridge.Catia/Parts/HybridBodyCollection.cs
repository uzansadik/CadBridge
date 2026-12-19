using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of hybrid bodies of a part.
/// </summary>
public sealed class HybridBodyCollection : CatiaCollection<HybridBody>
{
    internal HybridBodyCollection(
        ComSession session,
        IComHybridBodies com)
        : base(session, com, nameof(IComHybridBodies))
    {
    }

    private IComHybridBodies Com => View<IComHybridBodies>();

    /// <summary>
    /// Gets a hybrid body by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override HybridBody Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new HybridBody(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Adds a new empty hybrid body to the part.
    /// </summary>
    public HybridBody Add()
    {
        return new HybridBody(Session, Com.Add());
    }

    /// <summary>
    /// Gets a hybrid body by its one-based CATIA index.
    /// </summary>
    [IndexerName("HybridBodyAt")]
    public HybridBody this[int index] => Item(index);
}
