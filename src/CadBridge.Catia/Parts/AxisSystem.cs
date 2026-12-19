using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents an axis system of a part.
/// </summary>
public sealed class AxisSystem : CatiaObject
{
    internal AxisSystem(
        ComSession session,
        IComAxisSystem com)
        : base(session, com, nameof(IComAxisSystem))
    {
    }

    private IComAxisSystem Com => View<IComAxisSystem>();

    /// <summary>
    /// Gets or sets whether this axis system is the current one.
    /// </summary>
    public bool IsCurrent
    {
        get => Com.IsCurrent;
        set => Com.IsCurrent = value;
    }
}
