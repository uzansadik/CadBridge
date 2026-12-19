using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Products;

/// <summary>
/// Represents a CATIA product or product component.
/// </summary>
public sealed class Product : CatiaObject
{
    private IComProduct Com => View<IComProduct>();

    internal Product(
        ComSession session,
        IComProduct com)
        : base(session, com, nameof(IComProduct))
    {
    }

    internal IComProduct ComObject => Com;

    /// <summary>
    /// Gets or sets the part number of the reference product.
    /// </summary>
    public string PartNumber
    {
        get => Com.PartNumber;
        set => Com.PartNumber = value;
    }

    /// <summary>
    /// Gets or sets the revision of the reference product.
    /// </summary>
    public string Revision
    {
        get => Com.Revision;
        set => Com.Revision = value;
    }

    /// <summary>
    /// Gets or sets the definition of the reference product.
    /// </summary>
    public string Definition
    {
        get => Com.Definition;
        set => Com.Definition = value;
    }

    /// <summary>
    /// Gets or sets the nomenclature of the reference product.
    /// </summary>
    public string Nomenclature
    {
        get => Com.Nomenclature;
        set => Com.Nomenclature = value;
    }

    /// <summary>
    /// Gets or sets the reference product description.
    /// </summary>
    public string DescriptionRef
    {
        get => Com.DescriptionRef;
        set => Com.DescriptionRef = value;
    }

    /// <summary>
    /// Gets or sets the component instance description.
    /// </summary>
    public string DescriptionInst
    {
        get => Com.DescriptionInst;
        set => Com.DescriptionInst = value;
    }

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
    /// Gets the move of the product.
    /// </summary>
    public Parts.Move? Move
    {
        get
        {
            var move = Com.Move;

            return move is null
                ? null
                : new Parts.Move(Session, move);
        }
    }

    /// <summary>
    /// Gets the position of the product.
    /// </summary>
    public Parts.Position? Position
    {
        get
        {
            var position = Com.Position;

            return position is null
                ? null
                : new Parts.Position(Session, position);
        }
    }

    /// <summary>
    /// Gets the physical analysis of the product.
    /// </summary>
    public Parts.Analyze? Analyze
    {
        get
        {
            var analyze = Com.Analyze;

            return analyze is null
                ? null
                : new Parts.Analyze(Session, analyze);
        }
    }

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