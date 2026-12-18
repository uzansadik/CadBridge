using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Products;

/// <summary>
/// Represents a CATIA product or product component.
/// </summary>
public sealed class Product : CatiaObject
{
    private readonly ComReference<IComProduct> _reference;

    private IComProduct Com => _reference.Value;

    internal Product(
        ComSession session,
        IComProduct com)
        : base(session, (IComAnyObject)com)
    {
        _reference = session.Track(com);
    }

    internal IComProduct ComObject => Com;

    /// <summary>
    /// Gets the part number of the reference product.
    /// </summary>
    public string PartNumber => Com.PartNumber;

    /// <summary>
    /// Gets the revision of the reference product.
    /// </summary>
    public string Revision => Com.Revision;

    /// <summary>
    /// Gets the definition of the reference product.
    /// </summary>
    public string Definition => Com.Definition;

    /// <summary>
    /// Gets the nomenclature of the reference product.
    /// </summary>
    public string Nomenclature => Com.Nomenclature;

    /// <summary>
    /// Gets the reference product description.
    /// </summary>
    public string DescriptionRef => Com.DescriptionRef;

    /// <summary>
    /// Gets the component instance description.
    /// </summary>
    public string DescriptionInst => Com.DescriptionInst;

    /// <summary>
    /// Gets the associated reference product.
    /// </summary>
    public Product ReferenceProduct =>
        new Product(Session, Com.ReferenceProduct);

    /// <summary>
    /// Gets the child products.
    /// </summary>
    public ProductCollection Products =>
        new ProductCollection(Session, Com.Products);

    /// <summary>
    /// Updates the product.
    /// </summary>
    public void Update()
    {
        Com.Update();
    }

    /// <summary>
    /// Determines whether the product has a master shape.
    /// </summary>
    public bool HasMasterShapeRepresentation()
    {
        return Com.HasAMasterShapeRepresentation();
    }

    /// <summary>
    /// Gets the master shape representation file path.
    /// </summary>
    public string GetMasterShapeRepresentationPathName()
    {
        return Com.GetMasterShapeRepresentationPathName();
    }

    /// <summary>
    /// Gets the number of shape representations.
    /// </summary>
    public int GetNumberOfShapes()
    {
        return Com.GetNumberOfShapes();
    }
}