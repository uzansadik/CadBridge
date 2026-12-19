using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parts;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// Represents a two dimensional geometry element of a sketch.
/// </summary>
public class Geometry2D : GeometricElement
{
    internal Geometry2D(
        ComSession session,
        IComGeometry2D com)
        : base(session, com, nameof(IComGeometry2D))
    {
    }

    internal Geometry2D(
        ComSession session,
        object com,
        string name)
        : base(session, com, name)
    {
    }

    private IComGeometry2D Com => View<IComGeometry2D>();

    /// <summary>
    /// Gets or sets whether the element is a construction element.
    /// </summary>
    public bool IsConstruction
    {
        get => Com.Construction;
        set => Com.Construction = value;
    }
}

/// <summary>
/// Represents a two dimensional curve of a sketch.
/// </summary>
public class Curve2D : Geometry2D
{
    internal Curve2D(
        ComSession session,
        IComCurve2D com)
        : base(session, com, nameof(IComCurve2D))
    {
    }

    internal Curve2D(
        ComSession session,
        object com,
        string name)
        : base(session, com, name)
    {
    }

    private IComCurve2D Com => View<IComCurve2D>();

    /// <summary>
    /// Gets whether the curve is closed.
    /// </summary>
    public bool IsPeriodic => Com.IsPeriodic;

    /// <summary>
    /// Gets the length of the curve between two parameters.
    /// </summary>
    /// <param name="fromParameter">The start parameter.</param>
    /// <param name="toParameter">The end parameter.</param>
    public double GetLengthAtParam(
        double fromParameter,
        double toParameter)
    {
        double length = 0;

        Com.GetLengthAtParam(fromParameter, toParameter, ref length);

        return length;
    }

    /// <summary>
    /// Gets the point of the curve at a parameter.
    /// The array holds the X, Y and Z values.
    /// </summary>
    /// <param name="parameter">The curve parameter.</param>
    public double[] GetPointAtParam(double parameter)
    {
        return SafeArray.Read(
            (ref object[] buffer) =>
                Com.GetPointAtParam(parameter, ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents a two dimensional line of a sketch.
/// </summary>
public sealed class Line2D : Curve2D
{
    internal Line2D(
        ComSession session,
        IComLine2D com)
        : base(session, com, nameof(IComLine2D))
    {
    }

    private IComLine2D Com => View<IComLine2D>();

    /// <summary>
    /// Gets the origin of the line.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the direction of the line.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetDirection(ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents a two dimensional point of a sketch.
/// </summary>
public sealed class Point2D : Geometry2D
{
    internal Point2D(
        ComSession session,
        IComPoint2D com)
        : base(session, com, nameof(IComPoint2D))
    {
    }

    private IComPoint2D Com => View<IComPoint2D>();

    /// <summary>
    /// Gets the coordinates of the point.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetCoordinates()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetCoordinates(ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents a two dimensional circle of a sketch.
/// </summary>
public sealed class Circle2D : Curve2D
{
    internal Circle2D(
        ComSession session,
        IComCircle2D com)
        : base(session, com, nameof(IComCircle2D))
    {
    }

    private IComCircle2D Com => View<IComCircle2D>();

    /// <summary>
    /// Gets the radius of the circle.
    /// </summary>
    public double Radius => Com.Radius;

    /// <summary>
    /// Gets the centre of the circle.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetCenter()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetCenter(ref buffer),
            SafeArray.CoordinateLength);
    }
}
