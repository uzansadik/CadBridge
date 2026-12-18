using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a CATIA product document.
/// </summary>
public sealed class ProductDocument : Document
{
    private readonly ComReference<IComProductDocument> _reference;

    private IComProductDocument Com => _reference.Value;

    internal ProductDocument(
        ComSession session,
        IComDocument document,
        IComProductDocument com)
        : base(session, document)
    {
        _reference = session.Track(com);
    }

    /// <summary>
    /// Gets the root product of the document.
    /// </summary>
    public Product Product =>
        new Product(Session, Com.Product);

    /// <summary>
    /// Extracts a managed snapshot of the product tree.
    /// </summary>
    public ProductTreeNode GetTree()
    {
        return ProductTreeExtractor.Extract(Product);
    }
}