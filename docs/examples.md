# Examples

The examples in this document can be copied and run as they are. The
outputs were taken from a real CATIA V5 B32 session.

> **The identifiers are masked.** Document, part and instance names were
> replaced with `<...>`. The counts, the structure, the order and the
> output format are real.

The program behind the examples lives in
`samples/CadBridge.Catia.ConsoleSample`. It runs the same tour itself
with the `--demo` flag:

```powershell
CadBridge.ConsoleSample.exe --demo
```

## A complete program

```csharp
using CadBridge.Catia;
using CadBridge.Catia.Products;

// Runs on an STA thread.
ProductTreeNode snapshot;

using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument;

    if (!document.IsAssemblyDocument())
    {
        Console.WriteLine("The open document is not a CATProduct.");
        return;
    }

    snapshot = document.AsProductDocument().GetTree();
}

// The session is closed. The snapshot is still readable.
Console.WriteLine(snapshot.PartNumber);
```

## Example 1 — Read the tree and summarise it

```csharp
var summary = document.AsProductDocument()
    .GetTree()
    .Summarize();

Console.WriteLine(summary.TotalNodeCount);         // nodes including the root
Console.WriteLine(summary.LeafNodeCount);          // nodes without children
Console.WriteLine(summary.MaxDepth);               // the root is 0
Console.WriteLine(summary.InstanceCount);          // instances in use
Console.WriteLine(summary.UniqueReferenceCount);   // distinct references
Console.WriteLine(summary.Signature);              // SHA-256 of the tree
```

Output:

```
Tree summary
  Nodes              : 1454
  Leaves             : 1251
  Branches           : 203
  Max depth          : 5
  Widest branch      : 77
  Instances          : 1453
  Unique references  : 337
  Distinct part nos. : 338
  Signature          : A9754DDC18956F6CB6EEBEE6853EC8A45E7062D8584F9C5F43649DFC442737CA
```

The first nodes of the tree:

```
First 12 nodes
  <assembly> [<assembly> rev ]
    <sub-assembly> [<sub-assembly> rev ]
      <sub-assembly> [<sub-assembly> rev ]
        <part> [<part> rev 00]
          <part> [<part> rev 00]
            <part> [<part> rev 00]
              <part> [<part> rev 00]
                <part> [<part> rev ]
                  <part> [<part> rev ]
                    <part> [<part> rev ]
                      <part> [<part> rev ]
                        <part> [<part> rev ]
```

## Example 2 — Produce a bill of material

```csharp
var summary = document.AsProductDocument()
    .GetTree()
    .Summarize();

Console.WriteLine("  Part number          Rev  Used  Instances");

foreach (var line in summary.BomEntries)
{
    Console.WriteLine(
        $"  {line.PartNumber,-20} {line.Revision,-4} " +
        $"{line.UsageCount,4}  " +
        $"{string.Join(", ", line.InstanceNames)}");
}
```

Output:

```
  Part number          Rev  Used  Instances
  <sub-assembly>             1  <sub-assembly>.1
  <sub-assembly>             1  <sub-assembly>.1
  <part>             00      1  <part>.1
  <part>             00      1  <part>.1
  <part>             00      1  <part>.1
  <part>                    10  <part>.1, <part>.2, <part>.3, <part>.4, <part>.5, <part>.6, <part>.7, <part>.8, <part>.9, <part>.10
  <part>                     4  <part>.2, <part>.1, <part>.3, <part>.4
  <part>             00      1  <part>.1
  <part>             00      1  <part>.1
  <part>             00      6  <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1
  <part>             00     10  <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1, <part>.1
```

### What the output teaches

**Instance names are not unique.** In the two lines above, the same instance
name appears six and ten times. CATIA does not guarantee unique instance
names. Do not use the instance name as a key; the grouping key is the
**part number and the revision**.

**`Distinct part nos.` and `Unique references` cover different scopes.**
`UniquePartNumberCount` includes the root, `UniqueReferenceCount` does not;
the root is not a bill of material line. In the example above the
difference is one: 338 part numbers, 337 references.

## Example 3 — Bodies, shapes and parameters of a part

```csharp
var part = document.AsPartDocument().Part;

foreach (var body in part.Bodies)
{
    Console.WriteLine($"{body.Name}: {body.Shapes.Count} shapes");
}

foreach (var axis in part.AxisSystems)
{
    Console.WriteLine($"{axis.Name} current: {axis.IsCurrent}");
}

foreach (var parameter in part.Parameters)
{
    Console.WriteLine(
        $"{parameter.Name} = {parameter.ValueAsString} " +
        $"(read only: {parameter.IsReadOnly})");
}
```

Output:

```
<axis> current: True
<axis>\Origin\X = 0mm (read only: False)
<axis>\Origin\Y = 0mm (read only: False)
<axis>\Origin\Z = 0mm (read only: False)
<axis>\XAxis\X = 1 (read only: True)
<axis>\XAxis\Y = 0 (read only: True)
<axis>\XAxis\Z = 0 (read only: True)
<axis>\YAxis\X = 0 (read only: True)
<axis>\YAxis\Y = 1 (read only: True)
<axis>\YAxis\Z = 0 (read only: True)
<axis>\ZAxis\X = 0 (read only: True)
<axis>\ZAxis\Y = 0 (read only: True)
<axis>\ZAxis\Z = 1 (read only: True)
<axis>\Activity = true (read only: False)
<part number> = <part number> (read only: False)
<nomenclature> =  (read only: False)
<revision> = 00 (read only: False)
<description> = <description> (read only: False)
<definition> = <definition> (read only: False)
```

Parameter values carry their unit ("0mm"), and the axis direction
parameters are read only.

## Example 4 — The selection

```csharp
var selection = document.Selection;

Console.WriteLine($"{selection.Count} elements");

foreach (var element in selection)
{
    Console.WriteLine(element.Name);
}
```

Output:

```
0 elements
```

That is the output when nothing is selected. `Selection.Clear()` empties the
selection.

## Example 5 — The topology of a shape

The part services enumerate the faces, edges and vertices of a body. The
label of a boundary is not `Face1` but a generic naming label, and it is
the label that `GetBoundary` expects.

```csharp
var part = document.AsPartDocument().Part;

var body = part.Bodies.Item(1);

var services = part.PartServices;

var faces = services.GetSubElements(body, SubElementDimension.Face);

Console.WriteLine($"{faces.Count} faces");

string label = faces.Item(1).DisplayName;

var boundary = body.Shapes.GetBoundary(label);

Console.WriteLine(boundary.DisplayName);

var planar = boundary.AsFace()?.AsPlanarFace();

if (planar is not null)
{
    Console.WriteLine(string.Join(", ", planar.GetOrigin()));
    Console.WriteLine(string.Join(", ", planar.GetFirstAxis()));
    Console.WriteLine(string.Join(", ", planar.GetSecondAxis()));
}

var edge = services
    .GetSubElements(body, SubElementDimension.Edge)
    .Item(1)
    .AsBoundary()?
    .AsEdge()?
    .AsRectilinearEdge();

if (edge is not null)
{
    Console.WriteLine(string.Join(", ", edge.GetOrigin()));
    Console.WriteLine(string.Join(", ", edge.GetDirection()));
}
```

`AsFace()`, `AsEdge()` and `AsVertex()` return `null` when the boundary is
of another kind, so the null checks above are the normal case, not the
exception.

The sample program runs the same tour:

```powershell
CadBridge.ConsoleSample.exe --demo-topology
```

## Example 6 — The three dimensional viewer

```csharp
var viewer = catia.ActiveWindow.ActiveViewer;

var viewer3D = viewer.AsViewer3D();

var viewpoint = viewer3D.Viewpoint3D;

Console.WriteLine(string.Join(", ", viewpoint.GetOrigin()));
Console.WriteLine(string.Join(", ", viewpoint.GetSightDirection()));
Console.WriteLine(string.Join(", ", viewpoint.GetUpDirection()));

Console.WriteLine($"near {viewer3D.NearLimit}, far {viewer3D.FarLimit}");
Console.WriteLine($"light {viewer3D.LightingIntensity}");
Console.WriteLine($"rendering {viewer3D.RenderingMode}");
Console.WriteLine($"{viewer3D.LightSources.Count} light sources");

// Move the camera. This changes the view only.
viewer3D.Translate(new[] { 10.0, 0.0, 0.0 });
viewer3D.Rotate(new[] { 0.0, 0.0, 1.0 }, 45.0);
```

The sample program runs the same tour:

```powershell
CadBridge.ConsoleSample.exe --demo-viewing
```

## Example 7 — The measurement tool

```powershell
CadBridge.ConsoleSample.exe --benchmark --profile
```

Output:

```
Scenario A - One connection, consecutive GetTree calls.
  GetTree ms                : median 16329.54 | min 13176.29 | max 19793.02 | mean 16570.15
  Allocated bytes           : median 2,351,832 | min 2,325,072 | max 2,587,240 | mean 2,412,307
  Tracked refs (last round) : 26169 (+4361 per round, 20186 collected, 7 compactions)

COM call profile
  Profiled rounds           : 3
  Nodes per round           : 1454
  Traversal ms              : 16387.32
  COM call ms               : 16382.05
  Other ms                  : 5.27
  Calls per round           : 10176
    Products                :     1454 calls |    3978.64 ms |    0.912 ms avg |  24.29 %
    Count                   :     1454 calls |    3003.95 ms |    0.689 ms avg |  18.34 %
    Item                    :     1453 calls |    2886.74 ms |    0.662 ms avg |  17.62 %
    Name                    :     1454 calls |    1938.43 ms |    0.444 ms avg |  11.83 %
    ReferenceProduct        :     1453 calls |    1917.27 ms |    0.440 ms avg |  11.70 %
    PartNumber              :     1454 calls |    1457.17 ms |    0.334 ms avg |   8.89 %
    Revision                :     1454 calls |    1199.86 ms |    0.275 ms avg |   7.32 %
```

## Example 8 — Handling errors

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    // The HRESULT and the original exception are preserved.
    Console.WriteLine(ex.HResult);
}
```

When there is no active document:

```
There is no active CATIA document.
```

That is a readable message that replaces the `ArgumentNullException` the raw
behaviour produced.

## Example 9 — Coming back to a dead object

```csharp
using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument;

    var snapshot = document.AsProductDocument().GetTree();

    // The session is disposed here.
}

try
{
    _ = document.Name;
}
catch (ObjectDisposedException)
{
    Console.WriteLine("The session is closed, the access was rejected.");
}
```

Output:

```
The session is closed, the access was rejected.
```

## Read next

- [Usage guide](usage-guide.md) — the whole API
- [Product tree and BOM](product-tree-and-bom.md) — why the grouping rule is what it is
- [Measurement and performance](measurement-and-performance.md) — what the numbers mean
