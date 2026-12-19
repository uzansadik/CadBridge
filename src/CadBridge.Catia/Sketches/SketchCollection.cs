using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// Represents the collection of sketches of a body.
/// </summary>
public sealed class SketchCollection : CatiaCollection<Sketch>
{
    internal SketchCollection(
        ComSession session,
        IComSketches com)
        : base(session, com, nameof(IComSketches))
    {
    }

    private IComSketches Com => View<IComSketches>();

    /// <summary>
    /// Gets a sketch by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Sketch Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Sketch(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a sketch by its one-based CATIA index.
    /// </summary>
    [IndexerName("SketchAt")]
    public Sketch this[int index] => Item(index);
}
