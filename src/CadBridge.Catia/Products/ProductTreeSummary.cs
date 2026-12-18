using System.Security.Cryptography;
using System.Text;

namespace CadBridge.Catia.Products;

/// <summary>
/// Represents stable statistics calculated from a product tree snapshot.
/// </summary>
public sealed record ProductTreeSummary
{
    /// <summary>
    /// Gets the total number of nodes in the tree, including the root node.
    /// </summary>
    public int TotalNodeCount { get; init; }

    /// <summary>
    /// Gets the number of leaf nodes in the tree.
    /// </summary>
    public int LeafNodeCount { get; init; }

    /// <summary>
    /// Gets the number of nodes that have at least one child.
    /// </summary>
    public int BranchNodeCount { get; init; }

    /// <summary>
    /// Gets the depth of the deepest node in the tree.
    /// The root node has depth zero.
    /// </summary>
    public int MaxDepth { get; init; }

    /// <summary>
    /// Gets the highest number of direct children found on a single node.
    /// </summary>
    public int MaxChildCount { get; init; }

    /// <summary>
    /// Gets the number of distinct part numbers found in the tree.
    /// The comparison is ordinal and empty values count as one value.
    /// </summary>
    public int UniquePartNumberCount { get; init; }

    /// <summary>
    /// Gets the SHA-256 signature of the ordered tree content.
    /// Two snapshots of the same tree always produce the same signature.
    /// A different order, hierarchy, name or part number changes it.
    /// </summary>
    public string Signature { get; init; } = string.Empty;

    /// <summary>
    /// Calculates the statistics of a product tree snapshot.
    /// The calculation is read only and does not touch COM objects.
    /// </summary>
    /// <param name="root">The root node of the tree.</param>
    /// <returns>The calculated statistics.</returns>
    public static ProductTreeSummary Calculate(ProductTreeNode root)
    {
        ArgumentNullException.ThrowIfNull(root);

        var canonical = new StringBuilder();

        var partNumbers = new HashSet<string>(StringComparer.Ordinal);

        int totalNodeCount = 0;
        int leafNodeCount = 0;
        int maxDepth = 0;
        int maxChildCount = 0;

        var pending = new Stack<(ProductTreeNode Node, int Depth)>();

        pending.Push((root, 0));

        while (pending.Count > 0)
        {
            var (node, depth) = pending.Pop();

            totalNodeCount++;

            maxDepth = Math.Max(maxDepth, depth);

            IReadOnlyList<ProductTreeNode>? children = node.Children;

            int childCount = children?.Count ?? 0;

            maxChildCount = Math.Max(maxChildCount, childCount);

            if (childCount == 0)
            {
                leafNodeCount++;
            }

            partNumbers.Add(node.PartNumber);

            canonical
                .Append(depth)
                .Append('|')
                .Append(Escape(node.Name))
                .Append('|')
                .Append(Escape(node.PartNumber))
                .Append('\n');

            if (children is null)
            {
                continue;
            }

            for (int i = childCount - 1; i >= 0; i--)
            {
                pending.Push((children[i], depth + 1));
            }
        }

        return new ProductTreeSummary
        {
            TotalNodeCount = totalNodeCount,
            LeafNodeCount = leafNodeCount,
            BranchNodeCount = totalNodeCount - leafNodeCount,
            MaxDepth = maxDepth,
            MaxChildCount = maxChildCount,
            UniquePartNumberCount = partNumbers.Count,
            Signature = ComputeSignature(canonical.ToString()),
        };
    }

    private static string ComputeSignature(string canonical)
    {
        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(canonical));

        return Convert.ToHexString(hash);
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("|", "\\|", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    }
}
