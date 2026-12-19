using System.Runtime.InteropServices;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Exceptions;
using CadBridge.Catia.Viewing;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Represents a CATIA V5 application session.
/// </summary>
public sealed class CatiaApplication : IDisposable
{
    private const string ProgId = "CATIA.Application";

    private readonly ComSession _session;

    private readonly ComReference _reference;


    private IComApplication Com =>
        (IComApplication)_reference.Value;

    private CatiaApplication(
        ComSession session,
        IComApplication com)
    {
        _session = session;
        _reference = session.Track(com, nameof(IComApplication));
    }

    internal static CatiaApplication Create(
        ComSession session,
        IComApplication com)
    {
        return new CatiaApplication(session, com);
    }

    /// <summary>
    /// Connects to an existing CATIA application session.
    /// </summary>
    /// <returns>The connected CATIA application.</returns>
    /// <exception cref="CatiaConnectionException">
    /// A running CATIA session could not be accessed.
    /// </exception>
    public static CatiaApplication Connect()
    {
        return OpenSession(start: false);
    }

    /// <summary>
    /// Requests activation of a CATIA application.
    /// </summary>
    /// <returns>The activated CATIA application.</returns>
    public static CatiaApplication Start()
    {
        return OpenSession(start: true);
    }

    private static CatiaApplication OpenSession(bool start)
    {
        var session = new ComSession();

        try
        {
            var com = start
                ? ComRuntime.CreateInstance<IComApplication>(ProgId)
                : ComRuntime.GetActiveObject<IComApplication>(ProgId);

            return new CatiaApplication(session, com);
        }
        catch (Exception ex) when (
            ex is COMException or
            InvalidOperationException or
            InvalidCastException)
        {
            session.Dispose();

            throw new CatiaConnectionException(
                start
                    ? "Could not start CATIA."
                    : "Could not connect to CATIA.",
                ex);
        }
    }

    /// <summary>
    /// Gets the collection of CATIA windows.
    /// </summary>
    public WindowCollection Windows =>
        new WindowCollection(_session, Com.Windows);

    /// <summary>
    /// Gets the active CATIA window.
    /// </summary>
    public Window? ActiveWindow
    {
        get
        {
            var window = Com.ActiveWindow;

            return window is null
                ? null
                : new Window(_session, window);
        }
    }

    /// <summary>
    /// Gets the active CATIA document.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// CATIA has no active document.
    /// </exception>
    public Document ActiveDocument
    {
        get
        {
            IComDocument document = Com.ActiveDocument;

            if (document is null)
            {
                throw new InvalidOperationException(
                    "There is no active CATIA document.");
            }

            return new Document(_session, document);
        }
    }

    /// <summary>
    /// Gets the collection of CATIA documents.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// CATIA did not return a document collection.
    /// </exception>
    public DocumentCollection Documents
    {
        get
        {
            IComDocuments documents = Com.Documents;

            if (documents is null)
            {
                throw new InvalidOperationException(
                    "CATIA did not return a document collection.");
            }

            return new DocumentCollection(_session, documents);
        }
    }

    /// <summary>
    /// Gets diagnostic counters of the session.
    /// The counters describe how many COM references
    /// the session tracks and how many of them are still alive.
    /// </summary>
    public CatiaSessionStatistics SessionStatistics =>
        _session.GetStatistics();

    /// <summary>
    /// Gets the full path of the CATIA executable.
    /// </summary>
    public string FullName => Com.FullName;

    /// <summary>
    /// Gets the CATIA installation path.
    /// </summary>
    public string Path => Com.Path;

    /// <summary>
    /// Gets the application window caption.
    /// </summary>
    public string Caption => Com.Caption;

    /// <summary>
    /// Gets or sets the application visibility.
    /// </summary>
    public bool Visible
    {
        get => Com.Visible;
        set => Com.Visible = value;
    }

    /// <summary>
    /// Gets or sets whether CATIA is interactive.
    /// </summary>
    public bool Interactive
    {
        get => Com.Interactive;
        set => Com.Interactive = value;
    }

    /// <summary>
    /// Gets or sets whether file alerts are displayed.
    /// </summary>
    public bool DisplayFileAlerts
    {
        get => Com.DisplayFileAlerts;
        set => Com.DisplayFileAlerts = value;
    }

    /// <summary>
    /// Gets or sets whether screen refresh is enabled.
    /// </summary>
    public bool RefreshDisplay
    {
        get => Com.RefreshDisplay;
        set => Com.RefreshDisplay = value;
    }

    /// <summary>
    /// Gets or sets the local cache size.
    /// </summary>
    public int CacheSize
    {
        get => Com.CacheSize;
        set => Com.CacheSize = value;
    }

    /// <summary>
    /// Gets or sets the application window width.
    /// </summary>
    public float Width
    {
        get => Com.Width;
        set => Com.Width = value;
    }

    /// <summary>
    /// Gets or sets the application window height.
    /// </summary>
    public float Height
    {
        get => Com.Height;
        set => Com.Height = value;
    }

    /// <summary>
    /// Gets or sets the horizontal window position.
    /// </summary>
    public float Left
    {
        get => Com.Left;
        set => Com.Left = value;
    }

    /// <summary>
    /// Gets or sets the vertical window position.
    /// </summary>
    public float Top
    {
        get => Com.Top;
        set => Com.Top = value;
    }

    /// <summary>
    /// Gets the identifier of the active workbench.
    /// </summary>
    public string GetWorkbenchId()
    {
        return Com.GetWorkbenchId();
    }

    /// <summary>
    /// Exits CATIA and disposes the session.
    /// </summary>
    public void Quit()
    {
        Com.Quit();

        Dispose();
    }

    /// <summary>
    /// Disposes the CadBridge session without closing CATIA.
    /// </summary>
    public void Dispose()
    {
        _session.Dispose();

        GC.SuppressFinalize(this);
    }
}