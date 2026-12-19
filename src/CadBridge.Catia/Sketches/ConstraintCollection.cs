using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// Represents a collection of constraints.
/// </summary>
public sealed class ConstraintCollection : CatiaCollection<Constraint>
{
    internal ConstraintCollection(
        ComSession session,
        IComConstraints com)
        : base(session, com, nameof(IComConstraints))
    {
    }

    private IComConstraints Com => View<IComConstraints>();

    /// <summary>
    /// Gets the number of broken constraints.
    /// </summary>
    public int BrokenConstraintsCount => Com.BrokenConstraintsCount;

    /// <summary>
    /// Gets the number of constraints that are not up to date.
    /// </summary>
    public int UnUpdatedConstraintsCount => Com.UnUpdatedConstraintsCount;

    /// <summary>
    /// Gets a constraint by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Constraint Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Constraint(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a constraint by its one-based CATIA index.
    /// </summary>
    [IndexerName("ConstraintAt")]
    public Constraint this[int index] => Item(index);
}
