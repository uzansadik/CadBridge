using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Relations;

/// <summary>
/// Represents a collection of relations.
/// </summary>
public sealed class RelationCollection : CatiaCollection<Relation>
{
    internal RelationCollection(
        ComSession session,
        IComRelations com)
        : base(session, com, nameof(IComRelations))
    {
    }

    private IComRelations Com => View<IComRelations>();

    /// <summary>
    /// Gets a relation by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Relation Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Relation(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a relation by its one-based CATIA index.
    /// </summary>
    [IndexerName("RelationAt")]
    public Relation this[int index] => Item(index);
}
