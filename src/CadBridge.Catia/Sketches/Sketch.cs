using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parts;

namespace CadBridge.Catia.Sketches;

/// <summary>
/// Represents a two dimensional sketch of a body.
/// </summary>
public sealed class Sketch : CatiaObject
{
    internal Sketch(
        ComSession session,
        IComSketch com)
        : base(session, com, nameof(IComSketch))
    {
    }

    private IComSketch Com => View<IComSketch>();

    internal IComSketch ComObject => Com;

    /// <summary>
    /// Gets the geometric elements of the sketch.
    /// </summary>
    public GeometricElementCollection GeometricElements =>
        new GeometricElementCollection(Session, Com.GeometricElements);

    /// <summary>
    /// Gets the constraints of the sketch.
    /// </summary>
    public ConstraintCollection Constraints =>
        new ConstraintCollection(Session, Com.Constraints);

    /// <summary>
    /// Gets the factory that creates two dimensional geometry
    /// in the sketch.
    /// </summary>
    public Factory2D Factory2D =>
        new Factory2D(Session, Com.Factory2D);

    /// <summary>
    /// Gets the axis data of the sketch.
    /// The array holds the X, Y and Z values of the absolute axis.
    /// </summary>
    public double[] GetAbsoluteAxisData()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetAbsoluteAxisData(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Evaluates the sketch.
    /// </summary>
    public void Evaluate()
    {
        Com.Evaluate();
    }
}
