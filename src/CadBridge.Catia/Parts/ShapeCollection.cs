using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Topology;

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

    /// <summary>
    /// Gets a shape by its name.
    /// </summary>
    /// <param name="name">
    /// The name of the shape, for example the name of the feature
    /// that created it.
    /// </param>
    public Shape Item(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        object value = name;

        return new Shape(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a boundary of a shape by its label.
    /// </summary>
    /// <param name="label">
    /// The label of the boundary, for example <c>Face1</c>,
    /// <c>Edge2</c> or <c>Vertex3</c>.
    /// </param>
    /// <returns>The boundary.</returns>
    /// <exception cref="InvalidOperationException">
    /// CATIA did not return a boundary for the label.
    /// </exception>
    /// <remarks>
    /// CATIA V5 B32 refuses every label that was measured, including
    /// the generic naming label of a boundary and the plain names. The
    /// call reaches CATIA and fails with <c>E_FAIL</c>. The members of
    /// the part services, which enumerate the boundaries of a body,
    /// work on the same version.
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
