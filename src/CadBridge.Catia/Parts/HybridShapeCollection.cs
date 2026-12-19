using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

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
}
