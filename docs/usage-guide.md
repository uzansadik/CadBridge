# Usage guide

## Getting started

```csharp
using CadBridge.Catia;
using CadBridge.Catia.Products;

ProductTreeNode snapshot;

using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument.AsProductDocument();

    snapshot = document.GetTree();
}

Console.WriteLine(snapshot.PartNumber);
```

The snapshot is a managed copy. It stays readable after the session ends and
never exposes a live COM object.

## Threading

CATIA is a single threaded apartment. A session must be created and used on
one STA thread, and the library verifies this on every access.

```csharp
ProductTreeNode? snapshot = null;

var thread = new Thread(() =>
{
    using var catia = CatiaApplication.Connect();

    snapshot = catia.ActiveDocument
        .AsProductDocument()
        .GetTree();
});

thread.SetApartmentState(ApartmentState.STA);
thread.Start();
thread.Join();

// The snapshot is managed data and can be read from any thread.
Console.WriteLine(snapshot.PartNumber);
```

Thread pool threads are MTA, so this fails:

```csharp
// "CATIA sessions must be created on an STA thread."
await Task.Run(() => CatiaApplication.Connect());
```

The library does not provide an async facade. The measurement showed why
this is reasonable: connecting takes 0.52 ms while a tree read takes 12 to
20 s, so a dispatcher would not remove the wait, it would only add a
transport layer and a set of cancellation rules that cannot interrupt a
COM call anyway. Run the CATIA work on a dedicated STA thread and keep only
the managed snapshot outside it.

## Documents

```csharp
using var catia = CatiaApplication.Connect();

var documents = catia.Documents;

Console.WriteLine(documents.Count);

// Open an existing file.
var opened = documents.Open(@"C:\Projects\Assembly.CATProduct");

// Read a file without adding it to the session.
var read = documents.Read(@"C:\Projects\Assembly.CATProduct");

// Create a new empty product.
var created = documents.Add("Product");

created.SaveAs(@"C:\Projects\New.CATProduct");

// Derive a new document from an existing file.
var derived = documents.NewFrom(@"C:\Projects\Assembly.CATProduct");

// Export to a neutral format. CATIA V5 B32 accepts "stp" for STEP.
derived.ExportData(@"C:\Projects\Export.step", "stp");

derived.Close();
```

`ActiveDocument` throws `InvalidOperationException` when CATIA has no active
document.

## Products

```csharp
var product = catia.ActiveDocument.AsProductDocument().Product;

Console.WriteLine(product.PartNumber);
Console.WriteLine(product.Revision);

// The reference product carries the identity of the part.
Console.WriteLine(product.ReferenceProduct.PartNumber);

// The children of this instance.
foreach (var child in product.Products)
{
    Console.WriteLine($"{child.Name} ({child.PartNumber})");
}
```

### Writing metadata

The product metadata is writable. The DISPIDs were verified against the
CATIA V5 B32 type library.

```csharp
product.PartNumber = "SHAFT-001";
product.Revision = "B";
product.Nomenclature = "Shaft assembly";
product.Definition = "Main drive shaft";
product.DescriptionRef = "Reference description";
product.DescriptionInst = "Instance description";
```

Two behaviours are worth knowing:

- `DescriptionInst` is the description of an **instance**. On the root
  product it stays empty and a write has no effect.
- Part numbers are **unique inside a document**. CATIA uniquifies them and
  silently ignores a write that would duplicate one.

### Adding and removing components

```csharp
var products = product.Products;

// A new, empty product.
var added = products.AddNewProduct("CHILD-PN");

// Another instance of the same reference product.
products.AddComponent(added.ReferenceProduct);

// Remove by one-based index or by instance name.
products.Remove(1);
products.Remove("Child.1");
```

## Reading the tree

```csharp
var tree = catia.ActiveDocument.AsProductDocument().GetTree();

var summary = tree.Summarize();

Console.WriteLine(summary.TotalNodeCount);
Console.WriteLine(summary.MaxDepth);
Console.WriteLine(summary.Signature);
```

### Walking the tree

```csharp
static void Walk(ProductTreeNode node, int depth = 0)
{
    Console.WriteLine(
        $"{new string(' ', depth * 2)}{node.Name} " +
        $"[{node.PartNumber} rev {node.Revision}]");

    foreach (var child in node.Children)
    {
        Walk(child, depth + 1);
    }
}
```

### Producing a bill of material

```csharp
foreach (var line in summary.BomEntries)
{
    Console.WriteLine(
        $"{line.PartNumber} rev {line.Revision} " +
        $"x{line.UsageCount} " +
        $"({string.Join(", ", line.InstanceNames)})");
}
```

The grouping rule is the part number and the revision of the reference
product, compared ordinally. The root is not a line item. See the
[BOM document](product-tree-and-bom.md).

### Skipping the revision

```csharp
// About 7 % faster, but the BOM can no longer separate revisions.
var fast = catia.ActiveDocument
    .AsProductDocument()
    .GetTree(includeRevision: false);
```

## Parts and geometry

```csharp
var part = catia.ActiveDocument.AsPartDocument().Part;

foreach (var body in part.Bodies)
{
    Console.WriteLine($"{body.Name}: {body.Shapes.Count} shapes");
}

// The parameters and the relations of the part.
foreach (var parameter in part.Parameters)
{
    Console.WriteLine($"{parameter.Name} = {parameter.ValueAsString}");
}
```

### The topology of a shape

The part services enumerate the faces, edges and vertices of a body. Every
item is a reference whose `DisplayName` is the generic naming label of the
boundary, for example "Face of Pad.1".

```csharp
var body = part.Bodies.Item(1);

var services = part.PartServices;

var faces = services.GetSubElements(body, SubElementDimension.Face);

Console.WriteLine($"{faces.Count} faces");

foreach (var face in faces)
{
    Console.WriteLine(face.DisplayName);
}

var edges = services.GetSubElements(body, SubElementDimension.Edge);

var vertices = services.GetSubElements(body, SubElementDimension.Vertex);
```

`SubElementDimension` counts from zero: `Vertex`, `Edge` and `Face`.

### A reference to a single boundary

A boundary can be referenced by its **BRep name**. The name is the one
that CATIA uses in its own macros.

```csharp
var part = document.AsPartDocument().Part;

var body = part.Bodies.Item(1);

// The context is the feature the boundary belongs to.
var context = body.Shapes.Item("Pad.1");

const string Edge =
    "REdge:(Edge:(Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;1)));None:());" +
    "Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;2)));None:());" +
    "None:(Limits1:();Limits2:()));WithTemporaryBody;" +
    "WithoutBuildError;WithSelectingFeatureSupport)";

const string Face =
    "FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:());" +
    "WithTemporaryBody;WithoutBuildError;" +
    "WithInitialFeatureSupport;MonoFond;" +
    "MFBRepVersion_CXR3_SP2)";

var edge = part.CreateReferenceFromBRepName(Edge, context);
var face = part.CreateReferenceFromBRepName(Face, context);

Console.WriteLine(edge!.DisplayName);
Console.WriteLine(face!.DisplayName);
```

CATIA answers with a **normalised** name: the empty brackets carry a
`Cf8:` for an edge and a `Cf9:` for a face, and the name ends with the
version of the geometry kernel. The normalised name can be used as a
label again.

The geometry of a single boundary is a separate step, and it is not
available on CATIA V5 B32. The `GetBoundary` member of a shape
collection takes the label of the boundary, and CATIA refuses every
label that was measured. The references that the services return are
not topology objects either, so they cannot be read as a `Face` or a
`PlanarFace`.

The `Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`,
`RectilinearEdge` and `Vertex` wrappers are in place for it.

## Viewing

```csharp
var window = catia.ActiveWindow;

var viewer = window.ActiveViewer;

Console.WriteLine($"{viewer.Width}x{viewer.Height}");

// The camera of the document.
foreach (var camera in catia.ActiveDocument.Cameras)
{
    Console.WriteLine(camera.Type);
}

// A three dimensional viewer carries the viewpoint and the lighting.
var viewer3D = viewer.AsViewer3D();

var viewpoint = viewer3D.Viewpoint3D;

Console.WriteLine(string.Join(", ", viewpoint.GetOrigin()));
Console.WriteLine(string.Join(", ", viewpoint.GetSightDirection()));
Console.WriteLine(string.Join(", ", viewpoint.GetUpDirection()));

Console.WriteLine(viewer3D.NearLimit);
Console.WriteLine(viewer3D.FarLimit);
Console.WriteLine(viewer3D.LightingIntensity);
Console.WriteLine(viewer3D.RenderingMode);
Console.WriteLine(viewer3D.LightSources.Count);
```

`AsViewer3D()` and `AsViewer2D()` throw `InvalidOperationException` when the
viewer is not of that kind.

Moving the camera changes the view only. It does not change the document.

```csharp
viewer3D.Translate(new[] { 10.0, 0.0, 0.0 });
viewer3D.Rotate(new[] { 0.0, 0.0, 1.0 }, 45.0);

viewpoint.PutOrigin(new[] { 0.0, 0.0, 0.0 });
```

Writing the image to a file:

```csharp
viewer.CaptureToFile(@"C:\Temp\view.bmp", CaptureFormat.Bmp);
```

## The measurement tool

The sample program doubles as the measurement tool.

```powershell
# Timing, memory and the per call profile.
CadBridge.ConsoleSample.exe --benchmark --profile

# Ten rounds per scenario, three profile rounds.
CadBridge.ConsoleSample.exe --benchmark --profile `
  --iterations 10 --profile-iterations 3

# Only the second scenario.
CadBridge.ConsoleSample.exe --benchmark --scenario b

# Report somewhere else.
CadBridge.ConsoleSample.exe --benchmark --output C:\Temp\bench
```

The report is written as JSON and CSV into `artifacts/benchmarks` by default.

## The type library reader

```powershell
CadBridge.ConsoleSample.exe --type-lib `
  "C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\PSTypeLib.tlb" `
  --interface Product
```

Without `--interface` it lists the type libraries in the file. The reader is
the scriptable equivalent of OleView and is the recommended way to look up
a DISPID before adding a member to a COM contract.

## Known limitations

| Limitation | Note |
|---|---|
| No async facade | See the threading section above |
| The product tree carries the revision by default | Opt out with `includeRevision: false` |
| Live collection enumeration is fragile | If a document is closed while `Documents` is being enumerated, the enumeration fails with the underlying COM error |
| The part services need a body | `GetSubElements` counts the sub elements of a body. A geometric set has no solid and is refused |
| The geometry of a boundary is not readable | `GetBoundary` refuses every label on CATIA V5 B32 and the references are not topology objects |
| Windows only | `net10.0-windows`, CATIA is Windows only |
| A CATIA installation is required | Every operation drives a live CATIA |

## Read next

- [Lifecycle and errors](lifecycle-and-errors.md) — what happens when things fail
- [Testing strategy](testing.md) — how the behaviour is verified
