using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// Represents a CATIA window.
/// </summary>
public sealed class Window : CatiaObject
{
    internal Window(
        ComSession session,
        IComWindow com)
        : base(session, com, nameof(IComWindow))
    {
    }

    private IComWindow Com => View<IComWindow>();

    /// <summary>
    /// Gets or sets the caption of the window.
    /// </summary>
    public string Caption
    {
        get => Com.Caption;
        set => Com.Caption = value;
    }

    /// <summary>
    /// Gets or sets the width of the window.
    /// </summary>
    public int Width
    {
        get => Com.Width;
        set => Com.Width = value;
    }

    /// <summary>
    /// Gets or sets the height of the window.
    /// </summary>
    public int Height
    {
        get => Com.Height;
        set => Com.Height = value;
    }

    /// <summary>
    /// Gets the viewer that is active in the window.
    /// </summary>
    public Viewer? ActiveViewer
    {
        get
        {
            var viewer = Com.ActiveViewer;

            return viewer is null
                ? null
                : new Viewer(Session, viewer);
        }
    }

    /// <summary>
    /// Gets the viewers of the window.
    /// </summary>
    public ViewerCollection Viewers =>
        new ViewerCollection(Session, Com.Viewers);

    /// <summary>
    /// Brings the window to the front.
    /// </summary>
    public void Activate()
    {
        Com.Activate();
    }

    /// <summary>
    /// Prints the window into a file.
    /// </summary>
    /// <param name="fileName">The destination file path.</param>
    public void PrintToFile(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string value = fileName;

        Com.PrintToFile(ref value);
    }
}

/// <summary>
/// Represents the collection of CATIA windows.
/// </summary>
public sealed class WindowCollection : CatiaCollection<Window>
{
    internal WindowCollection(
        ComSession session,
        IComWindows com)
        : base(session, com, nameof(IComWindows))
    {
    }

    private IComWindows Com => View<IComWindows>();

    /// <summary>
    /// Gets a window by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Window Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Window(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a window by its one-based CATIA index.
    /// </summary>
    [IndexerName("WindowAt")]
    public Window this[int index] => Item(index);
}
