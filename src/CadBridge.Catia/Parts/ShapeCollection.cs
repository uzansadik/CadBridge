using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of shapes of a body.
/// </summary>
public sealed class ShapeCollection : CatiaCollection<Shape>
{
    internal ShapeCollection(
        ComSession session,
        IComShapes com)
        : base(session, com, nameof(IComShapes))
    {
    }

    private IComShapes Com => View<IComShapes>();

    /// <summary>
    /// Gets a shape by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Shape Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Shape(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a shape by its one-based CATIA index.
    /// </summary>
    [IndexerName("ShapeAt")]
    public Shape this[int index] => Item(index);
}
