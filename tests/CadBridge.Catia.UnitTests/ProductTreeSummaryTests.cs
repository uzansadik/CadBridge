using CadBridge.Catia.Products;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the product tree summary calculation.
/// These tests never touch COM and never need CATIA.
/// </summary>
public class ProductTreeSummaryTests
{
    [Fact]
    public void Calculate_CountsTheRootNodeAsASingleLeaf()
    {
        var root = new ProductTreeNode(
            "Root",
            "ROOT-PN",
            Array.Empty<ProductTreeNode>());

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(1, summary.TotalNodeCount);
        Assert.Equal(1, summary.LeafNodeCount);
        Assert.Equal(0, summary.BranchNodeCount);
        Assert.Equal(0, summary.MaxDepth);
        Assert.Equal(0, summary.MaxChildCount);
        Assert.Equal(1, summary.UniquePartNumberCount);
    }

    [Fact]
    public void Calculate_CountsNodesLeavesAndDepth()
    {
        var root = new ProductTreeNode(
            "Root",
            "ROOT-PN",
            new[]
            {
                new ProductTreeNode(
                    "ChildA",
                    "A-PN",
                    new[]
                    {
                        new ProductTreeNode(
                            "LeafA1",
                            "A1-PN",
                            Array.Empty<ProductTreeNode>()),
                    }),
                new ProductTreeNode(
                    "ChildB",
                    "B-PN",
                    Array.Empty<ProductTreeNode>()),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(4, summary.TotalNodeCount);
        Assert.Equal(2, summary.LeafNodeCount);
        Assert.Equal(2, summary.BranchNodeCount);
        Assert.Equal(2, summary.MaxDepth);
        Assert.Equal(2, summary.MaxChildCount);
        Assert.Equal(4, summary.UniquePartNumberCount);
    }

    [Fact]
    public void Calculate_CountsRepeatedPartNumbersOnce()
    {
        var root = new ProductTreeNode(
            "Root",
            "ROOT-PN",
            new[]
            {
                new ProductTreeNode(
                    "ChildA",
                    "SHARED-PN",
                    Array.Empty<ProductTreeNode>()),
                new ProductTreeNode(
                    "ChildB",
                    "SHARED-PN",
                    Array.Empty<ProductTreeNode>()),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(3, summary.TotalNodeCount);
        Assert.Equal(2, summary.UniquePartNumberCount);
    }

    [Fact]
    public void Calculate_ProducesTheSameSignatureForTheSameTree()
    {
        var first = CreateTree();
        var second = CreateTree();

        Assert.Equal(
            ProductTreeSummary.Calculate(first).Signature,
            ProductTreeSummary.Calculate(second).Signature);
    }

    [Fact]
    public void Calculate_ProducesADifferentSignatureForADifferentOrder()
    {
        var ordered = CreateTree();
        var swapped = CreateTree(swapped: true);

        Assert.NotEqual(
            ProductTreeSummary.Calculate(ordered).Signature,
            ProductTreeSummary.Calculate(swapped).Signature);
    }

    [Fact]
    public void Calculate_ProducesADifferentSignatureForADifferentName()
    {
        var original = CreateTree();
        var renamed = new ProductTreeNode(
            "Root",
            "ROOT-PN",
            new[]
            {
                new ProductTreeNode(
                    "Renamed",
                    "A-PN",
                    Array.Empty<ProductTreeNode>()),
                new ProductTreeNode(
                    "ChildB",
                    "B-PN",
                    Array.Empty<ProductTreeNode>()),
            });

        Assert.NotEqual(
            ProductTreeSummary.Calculate(original).Signature,
            ProductTreeSummary.Calculate(renamed).Signature);
    }

    [Fact]
    public void Summarize_ReturnsTheSameResultAsCalculate()
    {
        var root = CreateTree();

        Assert.Equal(
            ProductTreeSummary.Calculate(root).Signature,
            root.Summarize().Signature);
    }

    private static ProductTreeNode CreateTree(bool swapped = false)
    {
        var first = new ProductTreeNode(
            "ChildA",
            "A-PN",
            Array.Empty<ProductTreeNode>());

        var second = new ProductTreeNode(
            "ChildB",
            "B-PN",
            Array.Empty<ProductTreeNode>());

        return new ProductTreeNode(
            "Root",
            "ROOT-PN",
            swapped
                ? new[] { second, first }
                : new[] { first, second });
    }
}
