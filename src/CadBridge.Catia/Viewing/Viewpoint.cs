using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// Represents the viewpoint of a two dimensional viewer.
/// </summary>
public sealed class Viewpoint2D : CatiaObject
{
    internal Viewpoint2D(
        ComSession session,
        IComViewpoint2D com)
        : base(session, com, nameof(IComViewpoint2D))
    {
    }

    private IComViewpoint2D Com => View<IComViewpoint2D>();

    /// <summary>
    /// Gets the origin of the viewpoint.
    /// The array holds the two coordinates X and Y.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            2);
    }

    /// <summary>
    /// Sets the origin of the viewpoint.
    /// </summary>
    /// <param name="origin">The two coordinates X and Y.</param>
    public void PutOrigin(double[] origin)
    {
        ArgumentNullException.ThrowIfNull(origin);

        var buffer = new object[origin.Length];

        for (int index = 0; index < origin.Length; index++)
        {
            buffer[index] = origin[index];
        }

        Com.PutOrigin(ref buffer);
    }

    /// <summary>
    /// Gets or sets the zoom factor of the viewpoint.
    /// </summary>
    public double Zoom
    {
        get => Com.Zoom;
        set => Com.Zoom = value;
    }
}

/// <summary>
/// Represents the viewpoint of a three dimensional viewer.
/// </summary>
public sealed class Viewpoint3D : CatiaObject
{
    internal Viewpoint3D(
        ComSession session,
        IComViewpoint3D com)
        : base(session, com, nameof(IComViewpoint3D))
    {
    }

    private IComViewpoint3D Com => View<IComViewpoint3D>();

    /// <summary>
    /// Gets the origin of the viewpoint.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Sets the origin of the viewpoint.
    /// </summary>
    /// <param name="origin">The three coordinates X, Y and Z.</param>
    public void PutOrigin(double[] origin)
    {
        ArgumentNullException.ThrowIfNull(origin);

        var buffer = new object[origin.Length];

        for (int index = 0; index < origin.Length; index++)
        {
            buffer[index] = origin[index];
        }

        Com.PutOrigin(ref buffer);
    }

    /// <summary>
    /// Gets or sets the distance from the eye to the focus point.
    /// </summary>
    public double FocusDistance
    {
        get => Com.FocusDistance;
        set => Com.FocusDistance = value;
    }

    /// <summary>
    /// Gets the direction the camera looks at.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetSightDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetSightDirection(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Sets the direction the camera looks at.
    /// </summary>
    /// <param name="direction">The three coordinates X, Y and Z.</param>
    public void PutSightDirection(double[] direction)
    {
        ArgumentNullException.ThrowIfNull(direction);

        var buffer = new object[direction.Length];

        for (int index = 0; index < direction.Length; index++)
        {
            buffer[index] = direction[index];
        }

        Com.PutSightDirection(ref buffer);
    }

    /// <summary>
    /// Gets the up direction of the camera.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetUpDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetUpDirection(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Sets the up direction of the camera.
    /// </summary>
    /// <param name="direction">The three coordinates X, Y and Z.</param>
    public void PutUpDirection(double[] direction)
    {
        ArgumentNullException.ThrowIfNull(direction);

        var buffer = new object[direction.Length];

        for (int index = 0; index < direction.Length; index++)
        {
            buffer[index] = direction[index];
        }

        Com.PutUpDirection(ref buffer);
    }

    /// <summary>
    /// Gets or sets the projection of the viewpoint.
    /// </summary>
    public ProjectionMode ProjectionMode
    {
        get => (ProjectionMode)Com.ProjectionMode;
        set => Com.ProjectionMode = (int)value;
    }

    /// <summary>
    /// Gets or sets the zoom factor of the viewpoint.
    /// </summary>
    public double Zoom
    {
        get => Com.Zoom;
        set => Com.Zoom = value;
    }

    /// <summary>
    /// Gets or sets the field of view of the camera in degrees.
    /// </summary>
    public double FieldOfView
    {
        get => Com.FieldOfView;
        set => Com.FieldOfView = value;
    }
}
