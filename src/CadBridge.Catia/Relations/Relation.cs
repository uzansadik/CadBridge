using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Relations;

/// <summary>
/// Represents a relation of a part, such as a formula,
/// a check or a design table.
/// </summary>
public sealed class Relation : CatiaObject
{
    internal Relation(
        ComSession session,
        IComRelation com)
        : base(session, com, nameof(IComRelation))
    {
    }

    private IComRelation Com => View<IComRelation>();

    /// <summary>
    /// Gets whether the relation is a constant.
    /// </summary>
    public bool IsConst => Com.IsConst;

    /// <summary>
    /// Gets whether the relation is activated.
    /// </summary>
    public bool IsActivated => Com.Activated;
}
