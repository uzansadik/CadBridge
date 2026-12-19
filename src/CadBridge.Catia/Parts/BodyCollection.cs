using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the collection of bodies of a CATIA part.
/// </summary>
public sealed class BodyCollection : CatiaCollection<Body>
{
    internal BodyCollection(
        ComSession session,
        IComBodies com)
        : base(session, com, nameof(IComBodies))
    {
    }

    private IComBodies Com => View<IComBodies>();

    /// <summary>
    /// Gets a body by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Body Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Body(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Adds a new empty body to the part.
    /// </summary>
    public Body Add()
    {
        return new Body(Session, Com.Add());
    }

    /// <summary>
    /// Gets a body by its one-based CATIA index.
    /// </summary>
    [IndexerName("BodyAt")]
    public Body this[int index] => Item(index);
}
