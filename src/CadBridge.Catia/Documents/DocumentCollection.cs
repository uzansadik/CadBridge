using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a collection of CATIA documents.
/// </summary>
public sealed class DocumentCollection : CatiaCollection<Document>
{
    private readonly ComReference<IComDocuments> _reference;

    private IComDocuments Com => _reference.Value;

    internal DocumentCollection(
        ComSession session,
        IComDocuments com)
        : base(session, (IComCollection)com)
    {
        _reference = session.Track(com);
    }

    /// <summary>
    /// Creates a new document of the specified type.
    /// </summary>
    /// <param name="documentType">The CATIA document type.</param>
    public Document Add(string documentType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentType);

        return new Document(
            Session,
            Com.Add(ref documentType));
    }

    /// <inheritdoc />
    public override Document Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Document(
            Session,
            Com.Item(ref value));
    }

    /// <summary>
    /// Gets a document by its name.
    /// </summary>
    /// <param name="name">The document name.</param>
    public Document Item(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        object value = name;

        return new Document(
            Session,
            Com.Item(ref value));
    }

    /// <summary>
    /// Opens an existing CATIA document.
    /// </summary>
    /// <param name="fileName">The document file path.</param>
    public Document Open(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return new Document(
            Session,
            Com.Open(ref fileName));
    }

    /// <summary>
    /// Reads an existing CATIA document.
    /// </summary>
    /// <param name="fileName">The document file path.</param>
    public Document Read(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return new Document(
            Session,
            Com.Read(ref fileName));
    }

    /// <summary>
    /// Creates a new document from an existing file.
    /// </summary>
    /// <param name="fileName">The source file path.</param>
    public Document NewFrom(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return new Document(
            Session,
            Com.NewFrom(ref fileName));
    }

    /// <summary>
    /// Gets a document by its one-based CATIA index.
    /// </summary>
    [IndexerName("DocumentAt")]
    public Document this[int index] => Item(index);

    /// <summary>
    /// Gets a document by its name.
    /// </summary>
    [IndexerName("DocumentAt")]
    public Document this[string name] => Item(name);
}