# Product tree and BOM

## Why a snapshot

CATIA's product tree is made of live COM objects. It can be walked directly,
but three problems follow:

1. Any code that walks the tree has to run on the session's thread.
2. Once the tree has been read, the objects are still alive and the COM
   reference count grows.
3. Keeping the tree around ties its lifetime to the session's.

`GetTree()` therefore produces a **managed snapshot**. A snapshot:

- holds only `string` and `IReadOnlyList<ProductTreeNode>` fields,
- holds no COM reference,
- stays readable after the session ends,
- can be read from any thread.

## The node model

```csharp
public sealed record ProductTreeNode(
    string Name,                              // instance name
    string PartNumber,                        // part number of the reference
    IReadOnlyList<ProductTreeNode> Children)
{
    public string Revision { get; init; } = string.Empty;  // revision of the reference
    public int ChildCount => Children.Count;
    public bool IsLeaf => Children.Count == 0;
}
```

`Name` is the **instance** name ("Part1", "Shaft.1"). `PartNumber` and
`Revision` are the identity of the **reference** product.

## Reference versus instance

This is the most important concept in the model and the usual source of BOM
errors.

A CATIA assembly holds two kinds of object:

| Concept | What it is | Example |
|---|---|---|
| **Reference** (master) | The design itself. Part number, revision and geometry live here | The "Shaft.1" reference, revision A |
| **Instance** (occurrence) | One use of a reference inside an assembly | The "Shaft.1" instance at position X |

The same reference may be used many times in one assembly. The library
carries the distinction like this:

- `Product.Name` → the instance name
- `Product.PartNumber` → the part number of the reference
- `Product.Revision` → the revision of the reference
- `Product.ReferenceProduct` → the reference product itself
- `Product.Products` → the children of this instance

Every node of the tree snapshot represents an **instance** and carries the
identity of its reference (`PartNumber`, `Revision`).

> The children of an instance are the children of that instance. The
> `Products` collection of an instance shows the product tree of the
> reference.

## The summary

`ProductTreeSummary` holds the stable statistics of a tree:

```csharp
var summary = document.GetTree().Summarize();

summary.TotalNodeCount;          // nodes including the root
summary.LeafNodeCount;           // nodes without children
summary.BranchNodeCount;         // nodes with at least one child
summary.MaxDepth;                // depth of the deepest node, the root is 0
summary.MaxChildCount;           // widest branch of a single node
summary.UniquePartNumberCount;   // distinct part numbers
summary.InstanceCount;           // instances in use, the root excluded
summary.UniqueReferenceCount;    // distinct references, the number of BOM lines
summary.BomEntries;              // the grouped BOM lines
summary.Signature;               // SHA-256 signature of the tree
```

### The signature

The signature is a SHA-256 digest over the **ordered content** of the tree.
For every node, the depth, the instance name, the part number and the
revision are written in tree order.

Two reads that produced the same tree produce the same signature. A change
in order, hierarchy, name, part number or revision changes it. It answers
"did the assembly change?" without comparing names and paths.

The measurement tool checks this signature after every round. If the
signatures differ, the timing comparison is invalid and the report says so.

## The BOM grouping rule

The rule is defined explicitly and is also available as the
`ProductTreeSummary.GroupingRule` constant:

> **The part number and the revision of the reference product are compared
> ordinally. The root node is not a line item.**

```csharp
public sealed record ProductTreeBomEntry
{
    public string PartNumber { get; init; }
    public string Revision { get; init; }
    public int UsageCount { get; init; }              // how many instances use it
    public IReadOnlyList<string> InstanceNames { get; init; }
}
```

The lines are ordered by the **first occurrence** in the tree, not
alphabetically, so that the output follows the tree.

### Usage count versus unique reference count

These two numbers answer different questions and must not be mixed:

| Question | Counter | Example |
|---|---|---|
| How many parts does the assembly use? | `InstanceCount` | 1453 |
| How many distinct parts does it use? | `UniqueReferenceCount` | 338 |
| How many of this part are used? | `BomEntries[i].UsageCount` | 7 |

The usage count of a BOM line is the number of instances of that reference in
the assembly. When the same reference appears twice, it shows up as **one
line with a usage count of 2**.

## The cost of the revision

The tree snapshot carries the revision of the reference, because a correct
BOM cannot be produced without it. That costs one COM call per node.

Measured on an assembly of 1454 nodes:

| Measure | Value |
|---|---|
| Extra COM calls | 1454 |
| Extra COM time | 1200 ms, 7.3 % of the call time |
| Extra allocated bytes | 179 200 bytes (8.3 %) |

`GetTree` therefore has an overload with a flag:

```csharp
// The revision is read. The BOM separates two revisions of the
// same part number.
var full = document.GetTree();

// The revision is not read. The tree read is about 7 % faster, but
// the BOM can no longer separate revisions.
var fast = document.GetTree(includeRevision: false);
```

The default `GetTree()` reads the revision, because a BOM without revision
separation is wrong: two revisions of the same part number would be merged
into one line.

## Measured CATIA behaviour

Two behaviours that affect the tree and the BOM are pinned by tests.

### Part numbers are unique inside a document

`AddNewProduct` does not use the part number it is given; it produces a
unique one. A second product asked for "SAME-PN" receives "SAME-PN1".
Writing a part number that is already taken is silently ignored.

Consequence: **two references with the same part number and different
revisions cannot be created in one document.** That scenario is verified at
the rule level by a unit test, but it cannot be built in a live CATIA
session. Such an assembly can only be produced by editing the files outside
CATIA.

### The instance description only exists on a component

`Product.DescriptionInst` is the description of an *instance*. The root
product is not an instance, so the field stays empty and a write has no
effect. `DescriptionRef` is the description of the *reference* and can be
written on the root product as well.

## Unresolved references

When the reference of an instance cannot be resolved (an empty part number),
the grouping rule keeps it on a line of its own. This is verified at the
rule level by a unit test. It was not verified with an integration test,
because an unresolvable reference cannot be produced from inside CATIA.

## Read next

- [Measurement and performance](measurement-and-performance.md) — why the tree read takes this long
- [Usage guide](usage-guide.md) — how to use this API
