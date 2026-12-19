using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a hybrid shape of a hybrid body.
/// </summary>
public sealed class HybridShape : CatiaObject
{
    internal HybridShape(
        ComSession session,
        IComHybridShape com)
        : base(session, com, nameof(IComHybridShape))
    {
    }
}
