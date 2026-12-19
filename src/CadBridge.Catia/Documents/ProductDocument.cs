using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a CATIA product document.
/// </summary>
public sealed class ProductDocument : Document
{
    private IComProductDocument Com => View<IComProductDocument>();

    internal ProductDocument(
        ComSession session,
        IComDocument document,
        IComProductDocument com)
        : base(session, document, nameof(IComProductDocument))
    {
    }

    /// <summary>
    /// Gets the root product of the document.
    /// </summary>
    public Product Product =>
        new Product(Session, Com.Product);

    /// <summary>
    /// Extracts a managed snapshot of the product tree.
    /// The revision of the reference product is read for every node.
    /// </summary>
    public ProductTreeNode GetTree()
    {
        return GetTree(includeRevision: true);
    }

    /// <summary>
    /// Extracts a managed snapshot of the product tree.
    /// </summary>
    /// <param name="includeRevision">
    /// When false the revision of the reference product is not read.
    /// That saves one COM call per node, which measured around seven
    /// percent of the tree duration, but the bill of material can no
    /// longer separate two revisions of the same part number.
    /// </param>
    public ProductTreeNode GetTree(bool includeRevision)
    {
        return ProductTreeExtractor.Extract(Product, includeRevision);
    }
}