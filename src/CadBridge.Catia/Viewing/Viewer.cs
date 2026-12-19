using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// The format of a captured image.
/// </summary>
public enum CaptureFormat
{
    /// <summary>Computer Graphics Metafile.</summary>
    Cgm = 0,

    /// <summary>Enhanced Metafile.</summary>
    Emf = 1,

    /// <summary>Tagged image file format.</summary>
    Tiff = 2,

    /// <summary>Greyscale tagged image file format.</summary>
    TiffGreyScale = 3,

    /// <summary>Windows bitmap.</summary>
    Bmp = 4,

    /// <summary>Joint Photographic Experts Group.</summary>
    Jpeg = 5,

    /// <summary>Portable document format.</summary>
    Pdf = 6,

    /// <summary>Scalable vector graphics.</summary>
    Svg = 7,
}

/// <summary>
/// Represents a viewer of a CATIA window.
/// </summary>
public class Viewer : CatiaObject
{
    internal Viewer(
        ComSession session,
        object com,
        string name = nameof(IComViewer))
        : base(session, com, name)
    {
    }

    private IComViewer Com => View<IComViewer>();

    /// <summary>
    /// Gets the width of the viewer in pixels.
    /// </summary>
    public int Width => Com.Width;

    /// <summary>
    /// Gets the height of the viewer in pixels.
    /// </summary>
    public int Height => Com.Height;

    /// <summary>
    /// Gets or sets whether the viewer fills the window.
    /// </summary>
    public bool IsFullScreen
    {
        get => Com.FullScreen;
        set => Com.FullScreen = value;
    }

    /// <summary>
    /// Redraws the viewer.
    /// </summary>
    public void Update()
    {
        Com.Update();
    }

    /// <summary>
    /// Fits the whole scene into the viewer.
    /// </summary>
    public void Reframe()
    {
        Com.Reframe();
    }

    /// <summary>
    /// Zooms the viewer in.
    /// </summary>
    public void ZoomIn()
    {
        Com.ZoomIn();
    }

    /// <summary>
    /// Zooms the viewer out.
    /// </summary>
    public void ZoomOut()
    {
        Com.ZoomOut();
    }

    /// <summary>
    /// Brings the viewer to the front.
    /// </summary>
    public void Activate()
    {
        Com.Activate();
    }

    /// <summary>
    /// Captures the image of the viewer into a file.
    /// </summary>
    /// <param name="fileName">The destination file path.</param>
    /// <param name="format">The image format.</param>
    public void CaptureToFile(
        string fileName,
        CaptureFormat format = CaptureFormat.Bmp)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string value = fileName;

        Com.CaptureToFile((int)format, ref value);
    }

    /// <summary>
    /// Creates a new camera for the viewer.
    /// </summary>
    /// <returns>The new camera.</returns>
    public Camera NewCamera()
    {
        return new Camera(Session, Com.NewCamera());
    }

    /// <summary>
    /// Returns the viewer as a three dimensional viewer.
    /// </summary>
    /// <returns>The three dimensional viewer.</returns>
    /// <exception cref="InvalidOperationException">
    /// The viewer does not implement the CATIA Viewer3D interface.
    /// </exception>
    public Viewer3D AsViewer3D()
    {
        try
        {
            return new Viewer3D(Session, View<IComViewer3D>());
        }
        catch (InvalidCastException)
        {
            throw new InvalidOperationException(
                "The viewer does not implement the CATIA Viewer3D interface.");
        }
    }

    /// <summary>
    /// Returns the viewer as a two dimensional viewer.
    /// </summary>
    /// <returns>The two dimensional viewer.</returns>
    /// <exception cref="InvalidOperationException">
    /// The viewer does not implement the CATIA Viewer2D interface.
    /// </exception>
    public Viewer2D AsViewer2D()
    {
        try
        {
            return new Viewer2D(Session, View<IComViewer2D>());
        }
        catch (InvalidCastException)
        {
            throw new InvalidOperationException(
                "The viewer does not implement the CATIA Viewer2D interface.");
        }
    }
}

/// <summary>
/// Represents the collection of viewers of a window.
/// </summary>
public sealed class ViewerCollection : CatiaCollection<Viewer>
{
    internal ViewerCollection(
        ComSession session,
        IComViewers com)
        : base(session, com, nameof(IComViewers))
    {
    }

    private IComViewers Com => View<IComViewers>();

    /// <summary>
    /// Gets a viewer by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Viewer Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        return new Viewer(Session, Com.Item(index));
    }

    /// <summary>
    /// Gets a viewer by its one-based CATIA index.
    /// </summary>
    [IndexerName("ViewerAt")]
    public Viewer this[int index] => Item(index);
}
