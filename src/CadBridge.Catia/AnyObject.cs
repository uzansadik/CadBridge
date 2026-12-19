using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Wraps a CATIA object whose concrete type is not known.
/// It is used for objects that are found by name.
/// </summary>
internal sealed class AnyObject : CatiaObject
{
    internal AnyObject(
        ComSession session,
        IComAnyObject com)
        : base(session, com, nameof(IComAnyObject))
    {
    }
}
