using System.Security.Cryptography;
using System.Text;

namespace CadBridge.Catia.Products;

/// <summary>
/// Represents stable statistics calculated from a product tree snapshot.
/// </summary>
public sealed record ProductTreeSummary
{
    /// <summary>
    /// The rule that groups the bill of material lines.
    /// The part number and the revision of the reference product are
    /// compared ordinally. The root node is not a line item.
    /// </summary>
    public const string GroupingRule =
        "Grouped by the part number and the revision of the " +
        "reference product, compared ordinally. The root node is " +
        "not a line item.";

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
    /// The root node is included, so the value can be one higher than
    /// <see cref="UniqueReferenceCount"/>.
    /// </summary>
    public int UniquePartNumberCount { get; init; }

    /// <summary>
    /// Gets the number of component instances in the tree.
    /// The root node is not an instance.
    /// </summary>
    public int InstanceCount { get; init; }

    /// <summary>
    /// Gets the number of distinct references in the tree.
    /// It is the number of bill of material lines.
    /// </summary>
    public int UniqueReferenceCount { get; init; }

    /// <summary>
    /// Gets the grouped bill of material lines.
    /// The lines are ordered by the first occurrence in the tree.
    /// </summary>
    public IReadOnlyList<ProductTreeBomEntry> BomEntries { get; init; } = [];

    /// <summary>
    /// Gets the SHA-256 signature of the ordered tree content.
    /// Two snapshots of the same tree always produce the same signature.
    /// A different order, hierarchy, name, part number or revision
    /// changes it.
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

        var lines = new Dictionary<
            (string PartNumber, string Revision),
            BomLine>(new BomKeyComparer());

        var lineOrder = new List<(string PartNumber, string Revision)>();

        int totalNodeCount = 0;
        int leafNodeCount = 0;
        int instanceCount = 0;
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

            if (depth > 0)
            {
                instanceCount++;

                var key = (node.PartNumber, node.Revision);

                if (!lines.TryGetValue(key, out var line))
                {
                    line = new BomLine();

                    lines[key] = line;

                    lineOrder.Add(key);
                }

                line.UsageCount++;

                line.InstanceNames.Add(node.Name);
            }

            canonical
                .Append(depth).Append('|')
                .Append(Escape(node.Name)).Append('|')
                .Append(Escape(node.PartNumber)).Append('|')
                .Append(Escape(node.Revision)).Append('\n');

            if (children is null)
            {
                continue;
            }

            for (int i = childCount - 1; i >= 0; i--)
            {
                pending.Push((children[i], depth + 1));
            }
        }

        var entries = new List<ProductTreeBomEntry>(lineOrder.Count);

        foreach (var key in lineOrder)
        {
            var line = lines[key];

            entries.Add(new ProductTreeBomEntry
            {
                PartNumber = key.PartNumber,
                Revision = key.Revision,
                UsageCount = line.UsageCount,
                InstanceNames = line.InstanceNames.ToArray(),
            });
        }

        return new ProductTreeSummary
        {
            TotalNodeCount = totalNodeCount,
            LeafNodeCount = leafNodeCount,
            BranchNodeCount = totalNodeCount - leafNodeCount,
            MaxDepth = maxDepth,
            MaxChildCount = maxChildCount,
            UniquePartNumberCount = partNumbers.Count,
            InstanceCount = instanceCount,
            UniqueReferenceCount = entries.Count,
            BomEntries = entries,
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

    private sealed class BomLine
    {
        internal int UsageCount { get; set; }

        internal List<string> InstanceNames { get; } = [];
    }

    private sealed class BomKeyComparer :
        IEqualityComparer<(string PartNumber, string Revision)>
    {
        public bool Equals(
            (string PartNumber, string Revision) left,
            (string PartNumber, string Revision) right)
        {
            return string.Equals(
                left.PartNumber,
                right.PartNumber,
                StringComparison.Ordinal)
                && string.Equals(
                    left.Revision,
                    right.Revision,
                    StringComparison.Ordinal);
        }

        public int GetHashCode(
            (string PartNumber, string Revision) key)
        {
            return HashCode.Combine(
                StringComparer.Ordinal.GetHashCode(key.PartNumber),
                StringComparer.Ordinal.GetHashCode(key.Revision));
        }
    }
}
