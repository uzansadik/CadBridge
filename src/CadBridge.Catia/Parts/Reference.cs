using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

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
    public string DisplayName => Com.DisplayName;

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
