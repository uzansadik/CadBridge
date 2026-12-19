using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// The type of a constraint.
/// </summary>
public enum ConstraintType
{
    /// <summary>The constraint refers to another element.</summary>
    Reference = 0,

    /// <summary>A distance between two elements.</summary>
    Distance = 1,

    /// <summary>An element lies on another one.</summary>
    On = 2,

    /// <summary>Two elements share the same centre.</summary>
    Concentricity = 3,

    /// <summary>Two elements touch each other.</summary>
    Tangency = 4,

    /// <summary>A length.</summary>
    Length = 5,

    /// <summary>An angle.</summary>
    Angle = 6,

    /// <summary>An angle in a plane.</summary>
    PlanarAngle = 7,

    /// <summary>Two elements are parallel.</summary>
    Parallelism = 8,

    /// <summary>Two axes are parallel.</summary>
    AxisParallelism = 9,

    /// <summary>An element is horizontal.</summary>
    Horizontality = 10,

    /// <summary>Two elements are perpendicular.</summary>
    Perpendicularity = 11,

    /// <summary>Two axes are perpendicular.</summary>
    AxisPerpendicularity = 12,

    /// <summary>An element is vertical.</summary>
    Verticality = 13,

    /// <summary>A radius.</summary>
    Radius = 14,

    /// <summary>A symmetry.</summary>
    Symmetry = 15,

    /// <summary>A midpoint.</summary>
    MidPoint = 16,

    /// <summary>An equal distance.</summary>
    Equidistance = 17,

    /// <summary>A major radius.</summary>
    MajorRadius = 18,

    /// <summary>A minor radius.</summary>
    MinorRadius = 19,

    /// <summary>A surface contact.</summary>
    SurfContact = 20,

    /// <summary>A line contact.</summary>
    LinContact = 21,

    /// <summary>A point contact.</summary>
    PoncContact = 22,

    /// <summary>A chamfer.</summary>
    Chamfer = 23,

    /// <summary>A perpendicular chamfer.</summary>
    ChamferPerpend = 24,

    /// <summary>An annular contact.</summary>
    AnnulContact = 25,

    /// <summary>A cylinder radius.</summary>
    CylinderRadius = 26,

    /// <summary>A surface to surface continuity.</summary>
    StContinuity = 27,

    /// <summary>A distance between surfaces.</summary>
    StDistance = 28,

    /// <summary>A surface to surface discontinuity.</summary>
    SdContinuity = 29,

    /// <summary>A surface to surface shape.</summary>
    SdShape = 30,
}

/// <summary>
/// Whether a constraint drives or is driven by the model.
/// </summary>
public enum ConstraintMode
{
    /// <summary>The constraint drives the model.</summary>
    DrivingDimension = 0,

    /// <summary>The constraint is driven by the model.</summary>
    DrivenDimension = 1,
}

/// <summary>
/// The status of a constraint.
/// </summary>
public enum ConstraintStatus
{
    /// <summary>The constraint is satisfied.</summary>
    Ok = 0,

    /// <summary>Only the knowledge check is not satisfied.</summary>
    KnowledgeOnlyNotSatisfied = 1,

    /// <summary>The orientation or the side is wrong.</summary>
    WrongOrientOrSide = 2,

    /// <summary>The value is wrong.</summary>
    WrongValue = 3,

    /// <summary>The type of the geometric element is wrong.</summary>
    WrongGeomEltType = 4,

    /// <summary>The constraint is broken.</summary>
    Broken = 5,
}

/// <summary>
/// Represents a constraint of a sketch or a part.
/// </summary>
public sealed class Constraint : CatiaObject
{
    internal Constraint(
        ComSession session,
        IComConstraint com)
        : base(session, com, nameof(IComConstraint))
    {
    }

    private IComConstraint Com => View<IComConstraint>();

    /// <summary>
    /// Gets the type of the constraint.
    /// </summary>
    public ConstraintType Type => (ConstraintType)Com.Type;

    /// <summary>
    /// Gets the mode of the constraint.
    /// </summary>
    public ConstraintMode Mode => (ConstraintMode)Com.Mode;

    /// <summary>
    /// Gets the status of the constraint.
    /// </summary>
    public ConstraintStatus Status => (ConstraintStatus)Com.Status;

    /// <summary>
    /// Gets whether the constraint is inactive.
    /// </summary>
    public bool IsInactive => Com.IsInactive;
}
