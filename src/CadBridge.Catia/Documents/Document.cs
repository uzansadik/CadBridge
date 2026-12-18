using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Interop;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a CATIA document.
/// </summary>
public class Document: CatiaObject
{
    private readonly ComReference<IComDocument> _reference;

    private IComDocument Com => _reference.Value;

    internal Document(
        ComSession session,
        IComDocument com)
        : base(session, (IComAnyObject)com)
    {
        _reference = session.Track(com);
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
    /// <param name="format">The CATIA export format.</param>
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
    /// Determines whether this document is a product document.
    /// </summary>
    public bool IsProductDocument()
    {
        return Com  is IComProductDocument;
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
}