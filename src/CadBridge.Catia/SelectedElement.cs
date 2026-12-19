using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Represents an element of a selection.
/// </summary>
public sealed class SelectedElement : CatiaObject
{
    internal SelectedElement(
        ComSession session,
        IComSelectedElement com)
        : base(session, com, nameof(IComSelectedElement))
    {
    }
}
