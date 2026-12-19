using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of geometric elements of a part.
/// </summary>
public sealed class GeometricElementCollection :
    CatiaCollection<GeometricElement>
{
    internal GeometricElementCollection(
        ComSession session,
        IComGeometricElements com)
        : base(session, com, nameof(IComGeometricElements))
    {
    }

    private IComGeometricElements Com => View<IComGeometricElements>();

    /// <summary>
    /// Gets a geometric element by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override GeometricElement Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new GeometricElement(
            Session,
            Com.Item(ref value));
    }

    /// <summary>
    /// Gets a geometric element by its one-based CATIA index.
    /// </summary>
    [IndexerName("GeometricElementAt")]
    public GeometricElement this[int index] => Item(index);
}
