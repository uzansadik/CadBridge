using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a shape of a body.
/// </summary>
public sealed class Shape : CatiaObject
{
    internal Shape(
        ComSession session,
        IComShape com)
        : base(session, com, nameof(IComShape))
    {
    }
}
