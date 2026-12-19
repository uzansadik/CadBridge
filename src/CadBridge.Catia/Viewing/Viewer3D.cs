using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// Represents a three dimensional viewer of a CATIA window.
/// </summary>
public sealed class Viewer3D : Viewer
{
    internal Viewer3D(
        ComSession session,
        IComViewer3D com)
        : base(session, com, nameof(IComViewer3D))
    {
    }

    private IComViewer3D Com3D => View<IComViewer3D>();

    /// <summary>
    /// Gets or sets the viewpoint of the viewer.
    /// </summary>
    public Viewpoint3D? Viewpoint3D
    {
        get
        {
            var viewpoint = Com3D.Viewpoint3D;

            return viewpoint is null
                ? null
                : new Viewpoint3D(Session, viewpoint);
        }

        set
        {
            ArgumentNullException.ThrowIfNull(value);

            Com3D.Viewpoint3D = value.RawComAs<IComViewpoint3D>();
        }
    }

    /// <summary>
    /// Moves the camera along the given vector.
    /// </summary>
    /// <param name="vector">The three coordinates X, Y and Z.</param>
    public void Translate(double[] vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        var buffer = new object[vector.Length];

        for (int index = 0; index < vector.Length; index++)
        {
            buffer[index] = vector[index];
        }

        Com3D.Translate(ref buffer);
    }

    /// <summary>
    /// Rotates the camera around the given axis.
    /// </summary>
    /// <param name="axis">The three coordinates X, Y and Z of the axis.</param>
    /// <param name="angle">The rotation angle in degrees.</param>
    public void Rotate(double[] axis, double angle)
    {
        ArgumentNullException.ThrowIfNull(axis);

        var buffer = new object[axis.Length];

        for (int index = 0; index < axis.Length; index++)
        {
            buffer[index] = axis[index];
        }

        Com3D.Rotate(ref buffer, angle);
    }

    /// <summary>
    /// Gets the light sources of the viewer.
    /// </summary>
    public LightSourceCollection LightSources =>
        new LightSourceCollection(Session, Com3D.LightSources);

    /// <summary>
    /// Gets or sets the intensity of the lighting.
    /// </summary>
    public double LightingIntensity
    {
        get => Com3D.LightingIntensity;
        set => Com3D.LightingIntensity = value;
    }

    /// <summary>
    /// Gets or sets the lighting mode of the viewer.
    /// </summary>
    public LightingMode LightingMode
    {
        get => (LightingMode)Com3D.LightingMode;
        set => Com3D.LightingMode = (int)value;
    }

    /// <summary>
    /// Gets or sets the navigation style of the viewer.
    /// </summary>
    public NavigationStyle NavigationStyle
    {
        get => (NavigationStyle)Com3D.NavigationStyle;
        set => Com3D.NavigationStyle = (int)value;
    }

    /// <summary>
    /// Gets or sets the rendering mode of the viewer.
    /// </summary>
    public RenderingMode RenderingMode
    {
        get => (RenderingMode)Com3D.RenderingMode;
        set => Com3D.RenderingMode = (int)value;
    }

    /// <summary>
    /// Gets or sets the near clipping limit of the viewer.
    /// </summary>
    public double NearLimit
    {
        get => Com3D.NearLimit;
        set => Com3D.NearLimit = value;
    }

    /// <summary>
    /// Gets or sets the far clipping limit of the viewer.
    /// </summary>
    public double FarLimit
    {
        get => Com3D.FarLimit;
        set => Com3D.FarLimit = value;
    }

    /// <summary>
    /// Gets or sets the clipping mode of the viewer.
    /// </summary>
    public ClippingMode ClippingMode
    {
        get => (ClippingMode)Com3D.ClippingMode;
        set => Com3D.ClippingMode = (int)value;
    }

    /// <summary>
    /// Gets or sets whether the scene is foggy.
    /// </summary>
    public bool Foggy
    {
        get => Com3D.Foggy;
        set => Com3D.Foggy = value;
    }

    /// <summary>
    /// Gets or sets whether the ground is displayed.
    /// </summary>
    public bool Ground
    {
        get => Com3D.Ground;
        set => Com3D.Ground = value;
    }
}

/// <summary>
/// Represents a two dimensional viewer of a CATIA window.
/// </summary>
public sealed class Viewer2D : Viewer
{
    internal Viewer2D(
        ComSession session,
        IComViewer2D com)
        : base(session, com, nameof(IComViewer2D))
    {
    }

    private IComViewer2D Com2D => View<IComViewer2D>();

    /// <summary>
    /// Gets or sets the viewpoint of the viewer.
    /// </summary>
    public Viewpoint2D? Viewpoint2D
    {
        get
        {
            var viewpoint = Com2D.Viewpoint2D;

            return viewpoint is null
                ? null
                : new Viewpoint2D(Session, viewpoint);
        }

        set
        {
            ArgumentNullException.ThrowIfNull(value);

            Com2D.Viewpoint2D = value.RawComAs<IComViewpoint2D>();
        }
    }
}
