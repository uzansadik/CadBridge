# Overview

## The problem

CATIA V5 is a CAD system that is automated through COM. Its object model is
classic IDispatch: everything is an `IDispatch` call, every member is
addressed by a DISPID. That model is usable from .NET, but not as it comes:

- **Thread affinity.** CATIA runs in a single threaded apartment (STA). A COM
  object may only be touched on the thread that owns it. A call from the
  wrong thread fails in ways that are hard to read.
- **Lifetime.** When runtime COM wrappers are not released, the COM reference
  count grows. The library prefers dropping the managed reference over
  calling `ReleaseComObject`.
- **Type safety.** Calling through `dynamic` moves failures to runtime. A
  wrong DISPID or a wrong parameter type then breaks on a customer machine
  rather than in a build.
- **Error semantics.** A raw `COMException` does not say which step failed.

## The approach

CadBridge.Catia solves those four problems inside the library and leaves the
consumer with three rules:

1. Open and use a session on **one STA thread**.
2. Do **not** carry live COM objects outside that thread; extract managed
   snapshots instead.
3. `Dispose` closes the session's access, but **does not** close CATIA or
   any open document.

## Layers

```
┌──────────────────────────────────────────────────────────┐
│  Public API                                               │
│  CatiaApplication, Document, ProductDocument,             │
│  Product, ProductCollection, DocumentCollection,          │
│  ProductTreeNode, ProductTreeSummary, ProductTreeBomEntry │
├──────────────────────────────────────────────────────────┤
│  Managed snapshot                                        │
│  ProductTreeNode: Name, PartNumber, Revision, Children   │
│  No COM reference, no thread affinity, no session needed  │
├──────────────────────────────────────────────────────────┤
│  Wrappers                                                │
│  CatiaObject, CatiaCollection<T>                          │
│  Each wraps a COM call and is bound to its thread         │
├──────────────────────────────────────────────────────────┤
│  Session                                                 │
│  ComSession: thread ownership, dispose, tracking counters  │
│  ComReference: the single reference to a COM object        │
├──────────────────────────────────────────────────────────┤
│  COM contracts                                           │
│  IComApplication, IComDocument, IComProduct, IComProducts, │
│  IComCollection, IComAnyObject                            │
│  Hand written, IDispatch based, DISPIDs verified           │
└──────────────────────────────────────────────────────────┘
```

Each layer does one job and trusts the layer below. `Product.PartNumber`
only calls `Com.PartNumber`; the session check lives in `ComReference` and
the thread check lives in `ComSession`.

## Design decisions

### The session owns object lifetime

`CatiaApplication` creates a `ComSession`. A session never recognises a COM
object that does not belong to it; every wrapper is created with a reference
to its session. Disposing the session therefore invalidates every wrapper it
created, and access is rejected with `ObjectDisposedException`.

### A wrapper is a thin view

`CatiaObject` wraps a COM object and exposes `Name`. Derived classes
(`Product`, `Document`, `ProductDocument`) add their own interface. No
wrapper holds state; they all read from COM.

Derived classes do **not** track a second reference of their own. The base
class holds the object once, and a derived class reaches its own interface by
casting the tracked value. The measured result of this decision is 4361
instead of 8722 tracked references per tree. See the
[measurement document](measurement-and-performance.md).

### The snapshot is independent of COM

`ProductTreeNode` holds only `string`, `IReadOnlyList<ProductTreeNode>` and a
revision string. It holds no COM reference, so it:

- stays readable after the session ends,
- can be read from any thread,
- can be serialised, compared and summarised.

The summary of a tree carries a SHA-256 signature over its ordered content.
Two reads that produced the same tree produce the same signature. This
answers "did the assembly change?" without comparing names and paths.

### The library carries no business rules

There is no company, customer, ERP or user interface rule anywhere in the
library. "How should a BOM be grouped" is a business decision and belongs to
the consumer. The library offers one measurable, documented rule (see the
[BOM document](product-tree-and-bom.md)).

### The public surface stays predictable

The public surface is grouped by area. New members are added, never silently
substituted into an existing signature. `Item()` behaviour, the one-based
indices and the existing documentation are preserved.

## Scope

The library is specific to CATIA V5 and deliberately does **not** do:

- file path management, folder walking or version control
- report generation, email, ERP or database integration
- user interface
- automatic start-up, remote control or deployment

Those needs live in the consumer application. The library does one thing:
querying CATIA safely and measurably.

## Public API summary

| Area | Types |
|---|---|
| Session | `CatiaApplication`, `CatiaSessionStatistics`, `CatiaConnectionException` |
| Base | `CatiaObject`, `CatiaCollection<T>` |
| Documents | `Document`, `DocumentCollection`, `ProductDocument`, `PartDocument`, `Selection`, `SelectedElement` |
| Products | `Product`, `ProductCollection`, `ProductTreeNode`, `ProductTreeSummary`, `ProductTreeBomEntry` |
| Parts | `Part`, `Body`, `BodyCollection`, `HybridBody`, `HybridBodyCollection`, `Shape`, `ShapeCollection`, `Solid`, `ShapeInstance`, `AxisSystem`, `AxisSystemCollection`, `OriginElements`, `GeometricElement`, `GeometricElementCollection`, `GeometricType`, `Analyze`, `ShapeFactory`, `PartDesignFeature`, `PartServices`, `Position`, `Move` |
| Geometry | `Sketch`, `SketchCollection`, `Constraint`, `ConstraintCollection`, `ConstraintType`, `ConstraintMode`, `ConstraintStatus`, `Factory2D`, `Geometry2D`, `Curve2D`, `Line2D`, `Point2D`, `Circle2D` |
| Topology | `Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`, `RectilinearEdge`, `Vertex`, `Reference`, `ReferenceCollection` |
| Information | `Parameter`, `ParameterCollection`, `ParameterSet`, `Relation`, `RelationCollection` |
| Viewing | `Window`, `WindowCollection`, `Viewer`, `Viewer2D`, `Viewer3D`, `ViewerCollection`, `Viewpoint2D`, `Viewpoint3D`, `Camera`, `CameraCollection`, `LightSource`, `LightSourceCollection`, `CaptureFormat`, `CameraType`, `ProjectionMode`, `LightingMode`, `NavigationStyle`, `RenderingMode`, `ClippingMode` |

## Read next

- [The COM layer](com-interop.md) — how the contracts were verified and how the thread rules are enforced
- [Product tree and BOM](product-tree-and-bom.md) — the snapshot model and the grouping rule
- [Measurement and performance](measurement-and-performance.md) — where the numbers come from
