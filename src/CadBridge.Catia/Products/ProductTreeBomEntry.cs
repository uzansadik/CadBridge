namespace CadBridge.Catia.Products;

/// <summary>
/// Represents one grouped line of a product tree bill of material.
/// </summary>
public sealed record ProductTreeBomEntry
{
    /// <summary>
    /// Gets the part number of the reference product.
    /// </summary>
    public string PartNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the revision of the reference product.
    /// </summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>
    /// Gets the number of instances that use this reference.
    /// </summary>
    public int UsageCount { get; init; }

    /// <summary>
    /// Gets the instance names that use this reference.
    /// The order follows the tree order.
    /// </summary>
    public IReadOnlyList<string> InstanceNames { get; init; } = [];
}
