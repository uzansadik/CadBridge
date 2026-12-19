using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a collection of references to CATIA elements.
/// </summary>
public sealed class ReferenceCollection : CatiaCollection<Reference>
{
    internal ReferenceCollection(
        ComSession session,
        IComReferences com)
        : base(session, com, nameof(IComReferences))
    {
    }

    private IComReferences Com => View<IComReferences>();

    /// <summary>
    /// Gets a reference by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Reference Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Reference(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a reference by its one-based CATIA index.
    /// </summary>
    [IndexerName("ReferenceAt")]
    public Reference this[int index] => Item(index);
}
