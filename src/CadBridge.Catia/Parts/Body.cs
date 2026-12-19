using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a solid body of a CATIA part.
/// </summary>
public sealed class Body : CatiaObject
{
    internal Body(
        ComSession session,
        IComBody com)
        : base(session, com, nameof(IComBody))
    {
    }

    internal IComBody ComObject => View<IComBody>();

    /// <summary>
    /// Gets the shapes of the body.
    /// </summary>
    public ShapeCollection Shapes =>
        new ShapeCollection(Session, ComObject.Shapes);
}
