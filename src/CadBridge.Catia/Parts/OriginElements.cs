using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the origin elements of a part, the three base planes.
/// </summary>
public sealed class OriginElements : CatiaObject
{
    internal OriginElements(
        ComSession session,
        IComOriginElements com)
        : base(session, com, nameof(IComOriginElements))
    {
    }

    private IComOriginElements Com => View<IComOriginElements>();

    /// <summary>
    /// Gets the XY plane of the origin.
    /// </summary>
    public CatiaObject? PlaneXY => Wrap(Com.PlaneXY);

    /// <summary>
    /// Gets the YZ plane of the origin.
    /// </summary>
    public CatiaObject? PlaneYZ => Wrap(Com.PlaneYZ);

    /// <summary>
    /// Gets the ZX plane of the origin.
    /// </summary>
    public CatiaObject? PlaneZX => Wrap(Com.PlaneZX);

    private CatiaObject? Wrap(object? value)
    {
        return value is IComAnyObject any
            ? new AnyObject(Session, any)
            : null;
    }
}
