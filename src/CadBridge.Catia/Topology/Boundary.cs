using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Topology;

/// <summary>
/// Represents a boundary of a shape or a sketch.
/// A boundary is a face, an edge or a vertex. CATIA returns it
/// through the <c>GetBoundary</c> member of a shape or a sketch
/// collection and addresses it by its label, for example
/// <c>Face1</c> or <c>Edge3</c>.
/// </summary>
public class Boundary : CatiaObject
{
    internal Boundary(
        ComSession session,
        object com,
        string name = nameof(IComBoundary))
        : base(session, com, name)
    {
    }

    private IComReference Reference => (IComReference)RawCom;

    /// <summary>
    /// Gets the display name of the boundary.
    /// </summary>
    public string DisplayName => Reference.DisplayName;

    /// <summary>
    /// Composes this boundary with another one.
    /// CATIA returns a new reference that carries both elements.
    /// </summary>
    /// <param name="other">The boundary to compose with.</param>
    /// <returns>The composed reference.</returns>
    public Boundary ComposeWith(Boundary other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var composed = Reference.ComposeWith(
            (IComReference)other.RawCom);

        return new Boundary(Session, composed);
    }

    /// <summary>
    /// Returns the boundary as a face.
    /// </summary>
    /// <returns>The face, or null when the boundary is not a face.</returns>
    public Face? AsFace() => TryCast<IComFace, Face>(
        (session, com) => new Face(session, com));

    /// <summary>
    /// Returns the boundary as an edge.
    /// </summary>
    /// <returns>The edge, or null when the boundary is not an edge.</returns>
    public Edge? AsEdge() => TryCast<IComEdge, Edge>(
        (session, com) => new Edge(session, com));

    /// <summary>
    /// Returns the boundary as a vertex.
    /// </summary>
    /// <returns>
    /// The vertex, or null when the boundary is not a vertex.
    /// </returns>
    public Vertex? AsVertex() => TryCast<IComVertex, Vertex>(
        (session, com) => new Vertex(session, com));

    private protected TWrapper? TryCast<TCom, TWrapper>(
        Func<ComSession, object, TWrapper> factory)
        where TCom : class
        where TWrapper : Boundary
    {
        try
        {
            // The cast resolves the interface of the boundary
            // through the runtime interface cache.
            View<TCom>();

            return factory(Session, RawCom);
        }
        catch (InvalidCastException)
        {
            return null;
        }
    }
}

/// <summary>
/// Represents a face of a shape.
/// </summary>
public class Face : Boundary
{
    internal Face(
        ComSession session,
        object com,
        string name = nameof(IComFace))
        : base(session, com, name)
    {
    }

    /// <summary>
    /// Returns the face as a planar face.
    /// </summary>
    /// <returns>
    /// The planar face, or null when the face is not planar.
    /// </returns>
    public PlanarFace? AsPlanarFace() => TryCast<IComPlanarFace, PlanarFace>(
        (session, com) => new PlanarFace(session, com));

    /// <summary>
    /// Returns the face as a cylindrical face.
    /// </summary>
    /// <returns>
    /// The cylindrical face, or null when the face is not cylindrical.
    /// </returns>
    public CylindricalFace? AsCylindricalFace() =>
        TryCast<IComCylindricalFace, CylindricalFace>(
            (session, com) => new CylindricalFace(session, com));
}

/// <summary>
/// Represents a planar face of a shape.
/// </summary>
public sealed class PlanarFace : Face
{
    internal PlanarFace(
        ComSession session,
        object com)
        : base(session, com, nameof(IComPlanarFace))
    {
    }

    private IComPlanarFace Com => (IComPlanarFace)RawCom;

    /// <summary>
    /// Gets the origin of the face.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the first axis of the face.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetFirstAxis()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetFirstAxis(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the second axis of the face.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetSecondAxis()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetSecondAxis(ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents a cylindrical face of a shape.
/// </summary>
public sealed class CylindricalFace : Face
{
    internal CylindricalFace(
        ComSession session,
        object com)
        : base(session, com, nameof(IComCylindricalFace))
    {
    }

    private IComCylindricalFace Com => (IComCylindricalFace)RawCom;

    /// <summary>
    /// Gets the origin of the face.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the direction of the face.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetDirection(ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents an edge of a shape.
/// </summary>
public class Edge : Boundary
{
    internal Edge(
        ComSession session,
        object com,
        string name = nameof(IComEdge))
        : base(session, com, name)
    {
    }

    /// <summary>
    /// Returns the edge as a rectilinear edge.
    /// </summary>
    /// <returns>
    /// The rectilinear edge, or null when the edge is not rectilinear.
    /// </returns>
    public RectilinearEdge? AsRectilinearEdge() =>
        TryCast<IComRectilinearEdge, RectilinearEdge>(
            (session, com) => new RectilinearEdge(session, com));
}

/// <summary>
/// Represents a rectilinear edge of a shape.
/// </summary>
public sealed class RectilinearEdge : Edge
{
    internal RectilinearEdge(
        ComSession session,
        object com)
        : base(session, com, nameof(IComRectilinearEdge))
    {
    }

    private IComRectilinearEdge Com => (IComRectilinearEdge)RawCom;

    /// <summary>
    /// Gets the origin of the edge.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the direction of the edge.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetDirection(ref buffer),
            SafeArray.CoordinateLength);
    }
}

/// <summary>
/// Represents a vertex of a shape.
/// </summary>
public sealed class Vertex : Boundary
{
    internal Vertex(
        ComSession session,
        object com)
        : base(session, com, nameof(IComVertex))
    {
    }
}
