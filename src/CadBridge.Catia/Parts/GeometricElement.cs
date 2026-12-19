using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// The type of a geometric element.
/// </summary>
public enum GeometricElementType
{
    /// <summary>The type is unknown.</summary>
    Unknown = 0,

    /// <summary>A two dimensional axis.</summary>
    Axis2D = 1,

    /// <summary>A two dimensional point.</summary>
    Point2D = 2,

    /// <summary>A two dimensional line.</summary>
    Line2D = 3,

    /// <summary>A control point of a curve.</summary>
    ControlPoint2D = 4,

    /// <summary>A two dimensional circle.</summary>
    Circle2D = 5,

    /// <summary>A two dimensional hyperbola.</summary>
    Hyperbola2D = 6,

    /// <summary>A two dimensional parabola.</summary>
    Parabola2D = 7,

    /// <summary>A two dimensional ellipse.</summary>
    Ellipse2D = 8,

    /// <summary>A two dimensional spline.</summary>
    Spline2D = 9,

    /// <summary>A three dimensional point.</summary>
    Point = 10,

    /// <summary>A three dimensional line.</summary>
    Line = 11,

    /// <summary>A plane.</summary>
    Plane = 12,
}

/// <summary>
/// Represents a geometric element of a part, such as a point,
/// an axis or a plane.
/// </summary>
public class GeometricElement : CatiaObject
{
    internal GeometricElement(
        ComSession session,
        IComGeometricElement com)
        : base(session, com, nameof(IComGeometricElement))
    {
    }

    internal GeometricElement(
        ComSession session,
        object com,
        string name)
        : base(session, com, name)
    {
    }

    private IComGeometricElement Com => View<IComGeometricElement>();

    internal IComGeometricElement ComObject => Com;

    /// <summary>
    /// Gets the type of the geometric element.
    /// </summary>
    public GeometricElementType GeometricType =>
        (GeometricElementType)Com.GeometricType;

    /// <summary>
    /// Returns the element as a point.
    /// Returns null when the element is not a point.
    /// </summary>
    public Sketches.Point2D? AsPoint2D()
    {
        if (GeometricType != GeometricElementType.Point2D)
        {
            return null;
        }

        return new Sketches.Point2D(
            Session,
            (IComPoint2D)ComObject);
    }

    /// <summary>
    /// Returns the element as a line.
    /// Returns null when the element is not a line.
    /// </summary>
    public Sketches.Line2D? AsLine2D()
    {
        if (GeometricType != GeometricElementType.Line2D)
        {
            return null;
        }

        return new Sketches.Line2D(
            Session,
            (IComLine2D)ComObject);
    }

    /// <summary>
    /// Returns the element as a circle.
    /// Returns null when the element is not a circle.
    /// </summary>
    public Sketches.Circle2D? AsCircle2D()
    {
        if (GeometricType != GeometricElementType.Circle2D)
        {
            return null;
        }

        return new Sketches.Circle2D(
            Session,
            (IComCircle2D)ComObject);
    }
}
