using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a geometric element of a part, such as a point,
/// an axis or a plane.
/// </summary>
public sealed class GeometricElement : CatiaObject
{
    internal GeometricElement(
        ComSession session,
        IComGeometricElement com)
        : base(session, com, nameof(IComGeometricElement))
    {
    }
}
