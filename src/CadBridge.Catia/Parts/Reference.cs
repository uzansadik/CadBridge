using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Topology;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a reference to a geometric element or a sub element.
/// </summary>
public sealed class Reference : CatiaObject
{
    internal Reference(
        ComSession session,
        IComReference com)
        : base(session, com, nameof(IComReference))
    {
    }

    private IComReference Com => View<IComReference>();

    /// <summary>
    /// Gets the display name of the referenced element.
    /// </summary>
    /// <remarks>
    /// For a boundary this is the generic naming label of the
    /// boundary. The <c>GetBoundary</c> member of a shape collection
    /// expects that label.
    /// </remarks>
    public string DisplayName => Com.DisplayName;

    /// <summary>
    /// Returns the reference as a boundary.
    /// </summary>
    /// <returns>
    /// The boundary, or null when the reference does not point to a
    /// face, an edge or a vertex.
    /// </returns>
    public Boundary? AsBoundary()
    {
        try
        {
            View<IComBoundary>();

            return new Boundary(Session, RawCom);
        }
        catch (InvalidCastException)
        {
            return null;
        }
    }

    /// <summary>
    /// Composes this reference with another one.
    /// </summary>
    /// <param name="reference">The reference to compose with.</param>
    public Reference ComposeWith(Reference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);

        var composed = Com.ComposeWith(reference.ComObject);

        return new Reference(Session, composed);
    }

    internal IComReference ComObject => Com;
}
