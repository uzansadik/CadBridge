using CadBridge.Catia.Products;

namespace CadBridge.Catia.ConsoleSample.Demo;

/// <summary>
/// Runs a short read only tour of the library and prints what it sees.
/// It is the program behind the examples in the documentation.
/// </summary>
internal static class DemoRunner
{
    private const int NodeLimit = 12;

    private const int LineLimit = 12;

    internal static int Run()
    {
        Console.WriteLine("CadBridge.Catia demo");
        Console.WriteLine("====================");

        ProductTreeNode? tree = null;

        using (var catia = CatiaApplication.Connect())
        {
            Console.WriteLine();
            Console.WriteLine("Session");
            Console.WriteLine($"  CATIA           : {catia.Caption}");
            Console.WriteLine($"  Open documents  : {catia.Documents.Count}");

            var document = catia.ActiveDocument;

            Console.WriteLine($"  Active document : {document.Name}");
            Console.WriteLine($"  Document type   : {document.DocumentType}");
            Console.WriteLine($"  Saved           : {document.IsSaved}");

            if (!document.IsAssemblyDocument())
            {
                Console.WriteLine();
                Console.WriteLine(
                    "The active document is not a CATProduct, " +
                    "so there is no tree to read.");

                return 3;
            }

            var productDocument = document.AsProductDocument();

            Console.WriteLine();
            Console.WriteLine("Reading the product tree...");

            tree = productDocument.GetTree();

            var summary = tree.Summarize();

            Console.WriteLine();
            Console.WriteLine("Tree summary");
            Console.WriteLine($"  Nodes              : {summary.TotalNodeCount}");
            Console.WriteLine($"  Leaves             : {summary.LeafNodeCount}");
            Console.WriteLine($"  Branches           : {summary.BranchNodeCount}");
            Console.WriteLine($"  Max depth          : {summary.MaxDepth}");
            Console.WriteLine($"  Widest branch      : {summary.MaxChildCount}");
            Console.WriteLine($"  Instances          : {summary.InstanceCount}");
            Console.WriteLine($"  Unique references  : {summary.UniqueReferenceCount}");
            Console.WriteLine($"  Distinct part nos. : {summary.UniquePartNumberCount}");
            Console.WriteLine($"  Signature          : {summary.Signature}");

            Console.WriteLine();
            Console.WriteLine($"First {NodeLimit} nodes");

            PrintNodes(tree, new NodeBudget(NodeLimit));

            Console.WriteLine();
            Console.WriteLine($"Bill of material, first {LineLimit} lines");
            Console.WriteLine("  Part number          Rev  Used  Instances");

            foreach (var line in summary.BomEntries.Take(LineLimit))
            {
                Console.WriteLine(
                    $"  {line.PartNumber,-20} {line.Revision,-4} " +
                    $"{line.UsageCount,4}  " +
                    $"{string.Join(", ", line.InstanceNames)}");
            }

            Console.WriteLine();
            Console.WriteLine("Session counters");
            Console.WriteLine($"  Tracked references : {catia.SessionStatistics.TrackedReferenceCount}");
            Console.WriteLine($"  Live references    : {catia.SessionStatistics.LiveReferenceCount}");
            Console.WriteLine($"  Compactions        : {catia.SessionStatistics.CompactionCount}");
        }

        Console.WriteLine();
        Console.WriteLine("The session is closed and the snapshot is still readable:");
        Console.WriteLine(
            $"  {tree!.PartNumber} rev {tree.Revision}, " +
            $"{tree.ChildCount} children");

        return 0;
    }

    private static void PrintNodes(ProductTreeNode node, NodeBudget budget)
    {
        if (budget.Remaining <= 0)
        {
            return;
        }

        budget.Remaining--;

        Console.WriteLine(
            $"  {new string(' ', budget.Depth * 2)}{node.Name} " +
            $"[{node.PartNumber} rev {node.Revision}]");

        budget.Depth++;

        foreach (var child in node.Children)
        {
            PrintNodes(child, budget);
        }
    }

    private sealed class NodeBudget(int remaining)
    {
        internal int Remaining { get; set; } = remaining;

        internal int Depth { get; set; }
    }
}
