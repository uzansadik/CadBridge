using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Topology;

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

    /// <summary>
    /// Gets a boundary of a sketch by its label.
    /// </summary>
    /// <param name="label">
    /// The label of the boundary, for example <c>Edge1</c>.
    /// </param>
    /// <returns>The boundary.</returns>
    /// <exception cref="InvalidOperationException">
    /// CATIA did not return a boundary for the label.
    /// </exception>
    /// <remarks>
    /// CATIA V5 B32 refuses every label that was measured. The call
    /// reaches CATIA and fails with <c>E_FAIL</c>.
    /// </remarks>
    public Boundary GetBoundary(string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        string value = label;

        var boundary = Com.GetBoundary(ref value);

        if (boundary is null)
        {
            throw new InvalidOperationException(
                $"CATIA did not return the boundary '{label}'.");
        }

        return new Boundary(Session, boundary);
    }
}
