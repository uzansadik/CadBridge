using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Viewing;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a CATIA document.
/// </summary>
public class Document: CatiaObject
{
    private IComDocument Com => View<IComDocument>();

    internal Document(
        ComSession session,
        IComDocument com)
        : this(session, com, nameof(IComDocument))
    {
    }

    internal Document(
        ComSession session,
        IComDocument com,
        string name)
        : base(session, com, name)
    {
    }

    /// <summary>
    /// Gets the full name of the document.
    /// </summary>
    public string FullName => Com.FullName;

    /// <summary>
    /// Gets the directory path of the document.
    /// </summary>
    public string Path => Com.Path;

    /// <summary>
    /// Gets whether the document is read-only.
    /// </summary>
    public bool IsReadOnly => Com.ReadOnly;

    /// <summary>
    /// Gets whether the document has been saved
    /// without pending changes.
    /// </summary>
    public bool IsSaved => Com.Saved;

    /// <summary>
    /// Gets or sets whether hidden elements are visible.
    /// </summary>
    public bool SeeHiddenElements
    {
        get => Com.SeeHiddenElements;
        set => Com.SeeHiddenElements = value;
    }

    /// <summary>
    /// Gets the current document layer.
    /// </summary>
    public string CurrentLayer => Com.CurrentLayer;

    /// <summary>
    /// Gets the selection of the document.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// CATIA did not return a selection.
    /// </exception>
    public Selection Selection
    {
        get
        {
            var selection = Com.Selection as IComSelection;

            if (selection is null)
            {
                throw new InvalidOperationException(
                    "The document has no selection.");
            }

            return new Selection(Session, selection);
        }
    }

    /// <summary>
    /// Gets the cameras of the document.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// CATIA did not return a camera collection.
    /// </exception>
    public CameraCollection Cameras
    {
        get
        {
            var cameras = Com.Cameras;

            if (cameras is null)
            {
                throw new InvalidOperationException(
                    "The document has no camera collection.");
            }

            return new CameraCollection(Session, cameras);
        }
    }

    /// <summary>
    /// Gets the current document filter.
    /// </summary>
    public string CurrentFilter => Com.CurrentFilter;

    /// <summary>
    /// Activates the document.
    /// </summary>
    public void Activate()
    {
        Com.Activate();
    }

    /// <summary>
    /// Saves the document.
    /// </summary>
    public void Save()
    {
        Com.Save();
    }

    /// <summary>
    /// Saves the document to the specified file.
    /// </summary>
    /// <param name="fileName">The destination file path.</param>
    public void SaveAs(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        Com.SaveAs(ref fileName);
    }

    /// <summary>
    /// Exports the document using the specified format.
    /// </summary>
    /// <param name="fileName">The destination file path.</param>
    /// <param name="format">
    /// The CATIA export format. CATIA V5 B32 accepts "stp" for STEP
    /// and rejects "STEP" with a failed method call. The file
    /// extension does not select the format.
    /// </param>
    public void ExportData(string fileName, string format)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(format);

        Com.ExportData(ref fileName, ref format);
    }

    /// <summary>
    /// Closes the document.
    /// </summary>
    public void Close()
    {
        Com.Close();
    }

    /// <summary>
    /// Gets the CATIA document type of this document,
    /// for example <c>CATProduct</c> or <c>CATPart</c>.
    /// The type is taken from the extension of the document name.
    /// It is empty when the document has no extension.
    /// </summary>
    public string DocumentType
    {
        get
        {
            // The Path property of this class hides System.IO.Path.
            string extension = System.IO.Path.GetExtension(Name);

            return extension.Length > 1
                ? extension[1..]
                : string.Empty;
        }
    }

    /// <summary>
    /// Determines whether this document is a product document.
    /// </summary>
    /// <remarks>
    /// CATIA derives <c>PartDocument</c> and <c>DraftingDocument</c>
    /// from <c>ProductDocument</c>. A part document therefore also
    /// answers true to this check.
    /// Use <see cref="IsAssemblyDocument"/> to test for a CATProduct
    /// assembly document.
    /// </remarks>
    public bool IsProductDocument()
    {
        return Com  is IComProductDocument;
    }

    /// <summary>
    /// Determines whether this document is a CATProduct assembly document.
    /// </summary>
    public bool IsAssemblyDocument()
    {
        return string.Equals(
            DocumentType,
            "CATProduct",
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Converts this document to a product document.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The document is not a product document.
    /// </exception>
    public ProductDocument AsProductDocument()
    {
        var document = Com;

        if (document is not IComProductDocument product)
        {
            throw new InvalidOperationException(
                "The document is not a product document.");
        }

        return new ProductDocument(
            Session,
            document,
            product);
    }

    /// <summary>
    /// Converts this document to a part document.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The document is not a part document.
    /// </exception>
    public PartDocument AsPartDocument()
    {
        var document = Com;

        if (document is not IComPartDocument part)
        {
            throw new InvalidOperationException(
                "The document is not a part document.");
        }

        return new PartDocument(
            Session,
            document,
            part);
    }
}