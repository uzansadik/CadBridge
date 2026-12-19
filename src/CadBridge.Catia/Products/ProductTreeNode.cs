namespace CadBridge.Catia.Products;

/// <summary>
/// Represents a snapshot of a CATIA product tree node.
/// </summary>
/// <param name="Name">The product instance name.</param>
/// <param name="PartNumber">The reference part number.</param>
/// <param name="Children">The child product nodes.</param>
public sealed record ProductTreeNode(
    string Name,
    string PartNumber,
    IReadOnlyList<ProductTreeNode> Children)
{
    /// <summary>
    /// Gets the revision of the reference product.
    /// It is empty when the revision was not read.
    /// </summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>
    /// Gets the number of direct child products.
    /// </summary>
    public int ChildCount => Children.Count;

    /// <summary>
    /// Gets whether the node has no child products.
    /// </summary>
    public bool IsLeaf => Children.Count == 0;

    /// <summary>
    /// Calculates stable statistics for this node and its descendants.
    /// The calculation only reads the snapshot and never touches COM.
    /// </summary>
    /// <returns>The calculated statistics.</returns>
    public ProductTreeSummary Summarize()
    {
        return ProductTreeSummary.Calculate(this);
    }
}
