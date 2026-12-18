using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Products;

/// <summary>
/// Represents a collection of CATIA products.
/// </summary>
public sealed class ProductCollection : CatiaCollection<Product>
{
    private readonly ComReference<IComProducts> _reference;

    private IComProducts Com => _reference.Value;

    internal ProductCollection(
        ComSession session,
        IComProducts com)
        : base(session, (IComCollection)com)
    {
        _reference = session.Track(com);
    }

    /// <inheritdoc />
    public override Product Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Product(
            Session,
            Com.Item(ref value));
    }

    /// <summary>
    /// Gets a product by its instance name.
    /// </summary>
    /// <param name="name">The product instance name.</param>
    public Product Item(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        object value = name;

        return new Product(
            Session,
            Com.Item(ref value));
    }

    /// <summary>
    /// Adds a new product to the collection.
    /// </summary>
    /// <param name="partNumber">The product part number.</param>
    public Product AddNewProduct(string partNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(partNumber);

        return new Product(
            Session,
            Com.AddNewProduct(ref partNumber));
    }

    /// <summary>
    /// Adds an instance of an existing reference product.
    /// </summary>
    /// <param name="referenceProduct">The reference product.</param>
    public Product AddComponent(Product referenceProduct)
    {
        ArgumentNullException.ThrowIfNull(referenceProduct);

        if (!ReferenceEquals(Session, referenceProduct.Session))
        {
            throw new InvalidOperationException(
                "The product belongs to a different CATIA session.");
        }

        return new Product(
            Session,
            Com.AddComponent(referenceProduct.ComObject));
    }

    /// <summary>
    /// Adds a new component of the specified document type.
    /// </summary>
    /// <param name="documentType">The CATIA document type.</param>
    /// <param name="partNumber">The component part number.</param>
    public Product AddNewComponent(
        string documentType,
        string partNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentType);
        ArgumentException.ThrowIfNullOrWhiteSpace(partNumber);

        return new Product(
            Session,
            Com.AddNewComponent(
                ref documentType,
                ref partNumber));
    }

    /// <summary>
    /// Removes a component by its one-based index.
    /// </summary>
    /// <param name="index">The component index.</param>
    public void Remove(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        Com.Remove(ref value);
    }

    /// <summary>
    /// Removes a component by its instance name.
    /// </summary>
    /// <param name="name">The component instance name.</param>
    public void Remove(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        object value = name;

        Com.Remove(ref value);
    }

    /// <summary>
    /// Gets a product by its one-based CATIA index.
    /// </summary>
    [IndexerName("ProductAt")]
    public Product this[int index] => Item(index);

    /// <summary>
    /// Gets a product by its instance name.
    /// </summary>
    [IndexerName("ProductAt")]
    public Product this[string name] => Item(name);
}