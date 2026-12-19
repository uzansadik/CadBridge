using CadBridge.Catia.Products;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the bill of material grouping of a product tree snapshot.
/// These tests never touch CATIA.
/// </summary>
public class ProductTreeBomTests
{
    [Fact]
    public void Bom_GroupsRepeatedReferencesIntoOneLine()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Part1", "P1", "A"),
                Child("Part2", "P1", "A"),
                Child("Part3", "P1", "A"),
            })
        {
            Revision = "A",
        };

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(3, summary.InstanceCount);
        Assert.Equal(1, summary.UniqueReferenceCount);

        var entry = Assert.Single(summary.BomEntries);

        Assert.Equal("P1", entry.PartNumber);
        Assert.Equal("A", entry.Revision);
        Assert.Equal(3, entry.UsageCount);
        Assert.Equal(
            new[] { "Part1", "Part2", "Part3" },
            entry.InstanceNames);
    }

    [Fact]
    public void Bom_SeparatesDifferentRevisionsOfTheSamePartNumber()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Part1", "P1", "A"),
                Child("Part2", "P1", "B"),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(2, summary.InstanceCount);
        Assert.Equal(2, summary.UniqueReferenceCount);
        Assert.Equal(2, summary.BomEntries.Count);
        Assert.Equal("A", summary.BomEntries[0].Revision);
        Assert.Equal("B", summary.BomEntries[1].Revision);
        Assert.Equal(1, summary.BomEntries[0].UsageCount);
        Assert.Equal(1, summary.BomEntries[1].UsageCount);
    }

    [Fact]
    public void Bom_SeparatesSameNamedInstancesOfDifferentReferences()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Part1", "P1", "A"),
                Child("Part1", "P2", "A"),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(2, summary.InstanceCount);
        Assert.Equal(2, summary.UniqueReferenceCount);
        Assert.Equal("P1", summary.BomEntries[0].PartNumber);
        Assert.Equal("P2", summary.BomEntries[1].PartNumber);
    }

    [Fact]
    public void Bom_DoesNotCountTheRootAsALineItem()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Part1", "P1", "A"),
            })
        {
            Revision = "A",
        };

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(2, summary.TotalNodeCount);
        Assert.Equal(1, summary.InstanceCount);
        Assert.Equal(1, summary.UniqueReferenceCount);
        Assert.DoesNotContain(
            summary.BomEntries,
            entry => entry.PartNumber == "ASM-PN");
    }

    [Fact]
    public void Bom_CountsInstancesBelowBranches()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                new ProductTreeNode(
                    "Sub1",
                    "SUB-PN",
                    new[]
                    {
                        Child("Leaf1", "P1", "A"),
                        Child("Leaf2", "P1", "A"),
                    })
                {
                    Revision = "A",
                },
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(3, summary.InstanceCount);
        Assert.Equal(2, summary.UniqueReferenceCount);

        // The lines follow the order of the first occurrence.
        Assert.Equal("SUB-PN", summary.BomEntries[0].PartNumber);
        Assert.Equal(1, summary.BomEntries[0].UsageCount);
        Assert.Equal("P1", summary.BomEntries[1].PartNumber);
        Assert.Equal(2, summary.BomEntries[1].UsageCount);
    }

    [Fact]
    public void Bom_KeepsTheLinesInTheOrderOfTheFirstOccurrence()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Part1", "P1", "A"),
                Child("Part2", "P2", "A"),
                Child("Part3", "P1", "A"),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(
            new[] { "P1", "P2" },
            summary.BomEntries.Select(entry => entry.PartNumber));
    }

    [Fact]
    public void Bom_ChangesTheSignatureWhenTheRevisionChanges()
    {
        var first = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[] { Child("Part1", "P1", "A") });

        var second = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[] { Child("Part1", "P1", "B") });

        Assert.NotEqual(
            ProductTreeSummary.Calculate(first).Signature,
            ProductTreeSummary.Calculate(second).Signature);
    }

    [Fact]
    public void Bom_KeepsAnUnresolvedReferenceOnItsOwnLine()
    {
        var root = new ProductTreeNode(
            "Assembly",
            "ASM-PN",
            new[]
            {
                Child("Loaded", "P1", "A"),
                new ProductTreeNode(
                    "NotResolved",
                    string.Empty,
                    Array.Empty<ProductTreeNode>()),
            });

        var summary = ProductTreeSummary.Calculate(root);

        Assert.Equal(2, summary.InstanceCount);
        Assert.Equal(2, summary.UniqueReferenceCount);

        var unresolved = Assert.Single(
            summary.BomEntries,
            entry => entry.PartNumber.Length == 0);

        Assert.Equal(1, unresolved.UsageCount);
        Assert.Equal("NotResolved", unresolved.InstanceNames[0]);
    }

    private static ProductTreeNode Child(
        string name,
        string partNumber,
        string revision)
    {
        return new ProductTreeNode(
            name,
            partNumber,
            Array.Empty<ProductTreeNode>())
        {
            Revision = revision,
        };
    }
}
