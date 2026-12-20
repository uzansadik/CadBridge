using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Topology;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of hybrid shapes of a hybrid body.
/// </summary>
public sealed class HybridShapeCollection : CatiaCollection<HybridShape>
{
    internal HybridShapeCollection(
        ComSession session,
        IComHybridShapes com)
        : base(session, com, nameof(IComHybridShapes))
    {
    }

    private IComHybridShapes Com => View<IComHybridShapes>();

    /// <summary>
    /// Gets a hybrid shape by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override HybridShape Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new HybridShape(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a hybrid shape by its one-based CATIA index.
    /// </summary>
    [IndexerName("HybridShapeAt")]
    public HybridShape this[int index] => Item(index);

    /// <summary>
    /// Gets a boundary of a hybrid shape by its label.
    /// </summary>
    /// <param name="label">The label of the boundary.</param>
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
