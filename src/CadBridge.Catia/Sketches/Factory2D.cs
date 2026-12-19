using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// Creates two dimensional geometry in a sketch.
/// The sketch has to be in edition mode for the factory to work.
/// </summary>
public sealed class Factory2D : CatiaObject
{
    internal Factory2D(
        ComSession session,
        IComFactory2D com)
        : base(session, com, nameof(IComFactory2D))
    {
    }

    private IComFactory2D Com => View<IComFactory2D>();

    /// <summary>
    /// Creates a point.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    public Point2D CreatePoint(double x, double y)
    {
        return new Point2D(Session, Com.CreatePoint(x, y));
    }

    /// <summary>
    /// Creates a line between two points.
    /// </summary>
    /// <param name="x1">The X coordinate of the start point.</param>
    /// <param name="y1">The Y coordinate of the start point.</param>
    /// <param name="x2">The X coordinate of the end point.</param>
    /// <param name="y2">The Y coordinate of the end point.</param>
    public Line2D CreateLine(
        double x1,
        double y1,
        double x2,
        double y2)
    {
        return new Line2D(
            Session,
            Com.CreateLine(x1, y1, x2, y2));
    }

    /// <summary>
    /// Creates a closed circle.
    /// </summary>
    /// <param name="centerX">The X coordinate of the centre.</param>
    /// <param name="centerY">The Y coordinate of the centre.</param>
    /// <param name="radius">The radius.</param>
    public Circle2D CreateClosedCircle(
        double centerX,
        double centerY,
        double radius)
    {
        return new Circle2D(
            Session,
            Com.CreateClosedCircle(centerX, centerY, radius));
    }
}
