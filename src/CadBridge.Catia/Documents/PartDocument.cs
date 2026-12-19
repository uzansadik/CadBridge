using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parts;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.Documents;

/// <summary>
/// Represents a CATIA part document.
/// </summary>
public sealed class PartDocument : Document
{
    internal PartDocument(
        ComSession session,
        IComDocument document,
        IComPartDocument com)
        : base(session, document, nameof(IComPartDocument))
    {
    }

    private IComPartDocument Com => View<IComPartDocument>();

    /// <summary>
    /// Gets the part of the document.
    /// </summary>
    public Part Part =>
        new Part(Session, Com.Part);

    /// <summary>
    /// Gets the product of the document.
    /// A part document carries a product as well as a part.
    /// </summary>
    public Product Product =>
        new Product(Session, Com.Product);
}
