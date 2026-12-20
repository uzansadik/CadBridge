using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Sketches;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a hybrid body of a part.
/// A hybrid body holds geometry that is not a solid, such as
/// sketches, surfaces or wire bodies.
/// </summary>
public sealed class HybridBody : CatiaObject
{
    internal HybridBody(
        ComSession session,
        IComHybridBody com)
        : base(session, com, nameof(IComHybridBody))
    {
    }

    private IComHybridBody Com => View<IComHybridBody>();

    /// <summary>
    /// Gets the geometric elements of the hybrid body.
    /// </summary>
    public GeometricElementCollection GeometricElements =>
        new GeometricElementCollection(
            Session,
            Com.GeometricElements);

    /// <summary>
    /// Gets the solid bodies of the hybrid body.
    /// </summary>
    public BodyCollection Bodies =>
        new BodyCollection(Session, Com.Bodies);

    /// <summary>
    /// Gets the nested hybrid bodies.
    /// </summary>
    public HybridBodyCollection HybridBodies =>
        new HybridBodyCollection(Session, Com.HybridBodies);

    /// <summary>
    /// Gets the hybrid shapes of the hybrid body.
    /// </summary>
    public HybridShapeCollection HybridShapes =>
        new HybridShapeCollection(Session, Com.HybridShapes);

    /// <summary>
    /// Gets the sketches of the hybrid body.
    /// A sketch of a geometrical set is a hybrid sketch.
    /// </summary>
    public SketchCollection HybridSketches =>
        new SketchCollection(Session, Com.HybridSketches);
}
