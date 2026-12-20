# The COM layer

## CATIA's automation model

CATIA V5 exposes its object model over classic COM. Every reachable object
implements `IDispatch`, and every member is addressed by a DISPID. The type
information lives in separate type libraries (TLBs), and the interfaces an
object supports can only be asked for at runtime.

There are three ways to use that model from .NET:

| Route | Outcome |
|---|---|
| `dynamic` or `Type.InvokeMember` | No type safety; failures stay at runtime |
| Code generation from the type library (tlbimp, TlbExp) | External interop assembly dependency, generated code grows |
| Hand written contracts | Full control, no dependency, verifiable DISPIDs |

CadBridge takes the third route. The contracts live under
`src/CadBridge.Catia/Interop/Interfaces` and each one is declared `internal`.

## Type libraries

The automation type libraries of a CATIA V5 B32 installation live in:

```
C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\
```

| File | Contents |
|---|---|
| `PSTypeLib.tlb` | Product structure: `Product`, `Products`, `Publication`, `ProductDocument` |
| `InfTypeLib.tlb` | Shared interfaces: `AnyObject`, `Document`, `Application`, `Selection` |
| `MecModTypeLib.tlb` | Part module: `PartDocument`, `Part`, `Bodies` |

## How the DISPIDs were verified

The interop rules forbid guessing GUIDs, DISPIDs and enum values. The
DISPIDs were therefore read from the source.

The sample program has a `--type-lib` mode that reads a type library and
lists the members of an interface with their DISPIDs and invoke kinds. It is
the scriptable equivalent of OleView: it only reads, and it never generates
code.

```powershell
CadBridge.ConsoleSample.exe --type-lib `
  "C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\PSTypeLib.tlb" `
  --interface Product
```

The output shows directly which members of `Product` have a `put` (write)
accessor:

```
=== Product ===
Kind: TKIND_DISPATCH
  0x6005000B get    PartNumber (0 params)
  0x6005000B put    PartNumber (1 params)
  0x6005000D get    Revision (0 params)
  0x6005000D put    Revision (1 params)
  ...
```

The same reader confirmed that `Name` in the `IComAnyObject` contract is
writable (0x60040002 carries both a `get` and a `put`).

### The full IDL dumps

For the modules that were built later, the whole type library was exported
as IDL with OleView and read from there. The dumps are UTF-16 encoded and
have to be converted before they can be searched.

```powershell
Get-ChildItem *.IDL | ForEach-Object {
    $text = [System.IO.File]::ReadAllText(
        $_.FullName,
        [System.Text.Encoding]::Unicode)

    [System.IO.File]::WriteAllText(
        [System.IO.Path]::ChangeExtension($_.Name, "utf8.idl"),
        $text,
        (New-Object System.Text.UTF8Encoding($false)))
}
```

The IDL is the authority for three things the reader cannot show:

- the **kind** of an interface, whether it is `dual`, `odl` or `oleautomation`
- the **direction** of a parameter, `[in]`, `[out]` or `[in, out]`
- the **type** of a parameter, `VARIANT_BOOL` and `SAFEARRAY(VARIANT)` among
  them

That distinction already corrected one contract. `PartServices` is declared
as `odl, dual, oleautomation`, so it is callable through IDispatch. The
contract had been written as an old style vtable interface, which skipped
the four slots of IDispatch and shifted every call by that amount.

### Two rules of the .NET COM binder

The binder of .NET is stricter than COM itself. Two rules cost real time
to find.

**A return type cannot be an interface that the object does not
implement.** The member `GetSubElements` of the part services returns a
collection of references. Declaring that collection as the return type
of the contract fails with `DISP_E_PARAMNOTFOUND` before the call even
reaches CATIA:

```
System.OleAutBinder.ChangeType(Object value, Type type, CultureInfo cultureInfo)
System.RuntimeType.ForwardCallToInvokeMember(...)
```

The binder converts the returned object into the declared type and it
cannot do that for a COM interface. Declaring the return type as `object`
and casting the result in the wrapper works.

**An argument may be `object` or an interface the object already
implements.** The same `ChangeType` call runs for the arguments. It does
nothing when the argument is already of the declared type, so `object` and
a typed interface both pass.

**A member can be reached without its interface.** Some CATIA objects
answer the collection interface but not their own interface. The
collection of references that the part services return is such an object:
a query for the references interface fails with `E_NOINTERFACE`. The
`Item` member is still on the object and still has its DISPID, so the
library calls that one member by name. The public API stays strongly
typed; only this single place calls a member by name.

## The contracts

| Contract | IID | Scope |
|---|---|---|
| `IComAnyObject` | 7FAFF68C-2E6A-0000-0280-020AEF000000 | `Application`, `Parent`, `Name`, `GetItem` |
| `IComCollection` | 91D1D553-495C-11D1-A26E-0000F87546FD | `Name`, `Count`, `GetItem` |
| `IComApplication` | 7D2C8116-DC44-0000-0280-030BA6000000 | `Documents`, `ActiveDocument`, `Caption`, `Visible` and more |
| `IComDocuments` | 7FBD9BE6-3CBE-0000-0280-030BA6000000 | `Add`, `Item`, `Open`, `Read`, `NewFrom` |
| `IComDocument` | 7FBD9D5A-CFBA-0000-0280-030BA6000000 | `FullName`, `Path`, `Saved`, `Save`, `SaveAs`, `ExportData`, `Close` |
| `IComProductDocument` | C9090BFC-5B42-11D1-A124-080009DCA4AE | `Product` |
| `IComProduct` | 180C7AA4-5B43-11D1-A124-080009DCA4AE | `Products`, `PartNumber`, `Revision`, `ReferenceProduct`, `Update` |
| `IComProducts` | 01B73398-5B43-11D1-A124-080009DCA4AE | `AddComponent`, `AddNewProduct`, `Remove`, `Item` |

The later modules follow the same rules. Their contracts and the members
that were read from the IDL:

| Contract | IID | Scope |
|---|---|---|
| `IComPart` | D402D912-39A4-11D1-A26C-0000F87546FD | `Bodies`, `HybridBodies`, `GeometricElements`, `AxisSystems`, `OriginElements`, `Parameters`, `Relations`, `Constraints`, `Density`, `ShapeFactory`, `FindObjectByName`, `CreateReferenceFromGeometry` |
| `IComShapes` | 4865577D-3FF7-11D1-A26C-0000F87546FD | `Item`, `GetBoundary` |
| `IComSketches` | 680371C6-3B2B-11D1-A26C-0000F87546FD | `Item`, `GetBoundary` |
| `IComBoundary` | 58B6ADE0-1BAE-11D6-8060-0010B5D44AB2 | The base of `Face`, `Edge` and `Vertex` |
| `IComPlanarFace` | 1B7551D0-1BE1-11D6-8060-0010B5D44AB2 | `GetOrigin`, `GetFirstAxis`, `GetSecondAxis` |
| `IComCylindricalFace` | 29A45170-31F0-11D6-8066-0010B5D44AB2 | `GetOrigin`, `GetDirection` |
| `IComRectilinearEdge` | 339F6470-31F1-11D6-8066-0010B5D44AB2 | `GetOrigin`, `GetDirection` |
| `IComViewer` | 80BA5F08-1DAB-0000-0280-030BA6000000 | `FullScreen`, `Width`, `Height`, `Update`, `Reframe`, `ZoomIn`, `ZoomOut`, `CaptureToFile`, `NewCamera`, `Activate` |
| `IComViewer3D` | 7F8C8382-D814-0000-0280-030BA6000000 | `Viewpoint3D`, `Translate`, `Rotate`, `LightSources`, `LightingIntensity`, `LightingMode`, `NavigationStyle`, `RenderingMode`, `NearLimit`, `FarLimit`, `ClippingMode`, `Foggy`, `Ground` |
| `IComViewpoint3D` | 809B55CA-39CC-0000-0280-030BA6000000 | `GetOrigin`, `FocusDistance`, `GetSightDirection`, `GetUpDirection`, `ProjectionMode`, `Zoom`, `FieldOfView` |
| `IComCamera` | 80BA687F-12CE-0000-0280-030BA6000000 | `Type` |
| `IComPartServices` | 116B88F3-C75A-4DEB-88E8-3E3B8FDFA215 | `GetSubElements`, `GetNearSubElements` |

Selected DISPIDs:

| Member | DISPID |
|---|---|
| `Application.Documents` | 0x60050000 |
| `Application.ActiveDocument` | 0x60050001 |
| `AnyObject.Name` | 0x60040002 |
| `Collection.Count` | 0x60040004 |
| `Document.FullName` | 0x60050000 |
| `Document.SaveAs` | 0x60050014 |
| `Document.ExportData` | 0x60050015 |
| `Document.Close` | 0x60050016 |
| `Product.Products` | 0x60050000 |
| `Product.PartNumber` | 0x6005000B |
| `Product.Revision` | 0x6005000D |
| `Product.ReferenceProduct` | 0x6005001F |
| `Products.Item` | 0x60050005 |
| `Products.Remove` | 0x60050004 |

## Apartment rules

CATIA runs in a single threaded apartment. A session may only be used on the
thread that owns it. The library enforces this in three places:

1. The `ComSession` constructor requires `ApartmentState.STA`. Otherwise it
   throws `InvalidOperationException`:
   *"CATIA sessions must be created on an STA thread."*
2. Every COM access goes through `ComReference.Value`, which calls
   `ComSession.VerifyAccess()`. That checks both thread ownership and the
   disposed state.
3. `CatiaApplication.Connect()` on a non-STA thread fails with the message
   above. The behaviour is pinned by a unit test.

Thread pool threads are MTA. This pattern therefore **fails**:

```csharp
// Fails: "CATIA sessions must be created on an STA thread."
await Task.Run(() => CatiaApplication.Connect());
```

The working pattern runs the work on a dedicated STA thread:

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
```

## Session and reference tracking

`ComSession` does two things: it verifies thread ownership, and it counts the
COM references it tracks.

Every tracked reference is a `ComReference`. A `ComReference` holds a COM
object and verifies the session before handing it out. The session's own
reference list is built from **weak** references: when the wrapper object is
collected, the reference dies with it and is removed from the list at the next
compaction.

That weak list does two jobs:

- It keeps the RCW of short-lived wrappers from being kept alive. A long
  running session does not grow its reference list without bound.
- On dispose, every reference is cleared and the COM references are
  released.

The counters are available through `CatiaApplication.SessionStatistics` and
`CatiaObject.SessionStatistics`:

| Counter | Meaning |
|---|---|
| `TrackedReferenceCount` | References currently tracked |
| `TotalTrackedCount` | References tracked over the whole session lifetime |
| `LiveReferenceCount` | References whose owner is still alive |
| `DeadReferenceCount` | Collected references waiting for the next compaction |
| `CompactionCount` | Number of compactions performed |
| `RemovedReferenceCount` | References removed by compaction |

### One reference per object

Every wrapper tracks the COM object it wraps **once**. Derived classes reach
their own interface by casting the tracked value:

```csharp
public abstract class CatiaObject
{
    private readonly ComReference _reference;   // the single tracking

    public string Name
    {
        get => ((IComAnyObject)_reference.Value).Name;
        set => ((IComAnyObject)_reference.Value).Name = value;
    }

    protected TView View<TView>() where TView : class
        => (TView)_reference.Value;
}
```

The rule produced a measurable gain: the number of tracked references for a
1454 node tree dropped from 8722 to 4361, so the GC handle count dropped by
half as well. Details and measurements are in the
[measurement document](measurement-and-performance.md).

## Lifetime

| Event | Outcome |
|---|---|
| `session.Dispose()` | Every reference is cleared and the COM references are released |
| Access after `session.Dispose()` | `ObjectDisposedException` |
| `GetStatistics()` after dispose | Works and reports `IsDisposed` as true |
| Access from another thread | `InvalidOperationException` |
| Double `Dispose()` | Harmless |

`Dispose` does **not** close CATIA and does **not** close open documents. A
consumer that wants CATIA to exit calls `Quit()` explicitly.

## The safe array boundary

CATIA passes coordinates, directions and axis data as `SAFEARRAY(VARIANT)`.
The IDL marks those parameters as `[in, out]`: the caller provides the
array and the callee may **resize** it.

Passing such a parameter as `object[]` in C# **loses the data silently**.
The call succeeds, no error is raised, and the array comes back filled
with zeros:

| Signature | Outcome |
|---|---|
| `[In, Out] object[]` | The call succeeds, **the values come back as zero** |
| `ref object[]` | The values **arrive correctly** |

This was measured against a live CATIA B32 session. For the absolute
axis system:

| Value | `object[]` | `ref object[]` |
|---|---|---|
| X vector | 0, 0, 0 | **1, 0, 0** |
| Y vector | 0, 0, 0 | **0, 1, 0** |
| X axis | 0, 0, 0 | **1, 0, 0** |

Even though the array was allocated with the right length to begin
with. The library therefore collects the pattern in the `SafeArray`
helper and passes every safe array by reference.

## The error contract

COM errors travel upward unchanged. The library neither masks nor rewrites
the HRESULT or the original exception:

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    // ex.HResult and ex.InnerException are preserved.
}
```

`CatiaConnectionException` is used only when a session cannot be
established, and it carries the original cause as its `InnerException`.

Two situations that are detected on the managed side are reported with a
message of their own:

| Situation | Error |
|---|---|
| No active document | `InvalidOperationException`: *"There is no active CATIA document."* |
| No document collection | `InvalidOperationException`: *"CATIA did not return a document collection."* |

These messages were added because the raw behaviour was an
`ArgumentNullException`, which does not tell the user which situation
occurred.

For the full failure catalogue see the
[lifecycle and errors document](lifecycle-and-errors.md).
