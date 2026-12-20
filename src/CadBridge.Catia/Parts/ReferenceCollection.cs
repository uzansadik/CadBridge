using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a collection of references to CATIA elements.
/// </summary>
/// <remarks>
/// The collection is the one that the part services return. CATIA
/// hands out an object that answers the <c>Collection</c> interface
/// but not the <c>References</c> interface, so the item member is
/// called with the name of the member. The call itself still goes
/// through the DISPID of the interface, only the lookup of the
/// member is by name.
/// </remarks>
public sealed class ReferenceCollection : CatiaCollection<Reference>
{
    internal ReferenceCollection(
        ComSession session,
        IComCollection com)
        : base(session, com, nameof(IComCollection))
    {
    }

    /// <summary>
    /// Gets a reference by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Reference Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        var item = LateBound.Invoke(RawCom, "Item", value);

        if (item is not IComReference reference)
        {
            throw new InvalidOperationException(
                "CATIA did not return the reference.");
        }

        return new Reference(Session, reference);
    }

    /// <summary>
    /// Gets a reference by its one-based CATIA index.
    /// </summary>
    [IndexerName("ReferenceAt")]
    public Reference this[int index] => Item(index);
}
