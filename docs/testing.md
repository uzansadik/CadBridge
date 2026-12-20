# Testing strategy

The library has two test projects with different jobs.

| Project | Needs CATIA | Count | Purpose |
|---|---|---|---|
| `tests/CadBridge.Catia.UnitTests` | No | 65 | Lifetime rules, error contract, tree summary, grouping rule, viewing and topology marshalling |
| `tests/CadBridge.Catia.IntegrationTests` | Yes | 37 | Real behaviour against a live session |

## Unit tests

The unit tests never talk to CATIA. They exercise the managed rules:
dispose semantics, thread checks, error propagation, the tree summary and
the BOM grouping.

### The managed stand-in

The COM contracts are `internal`, and the project grants
`InternalsVisibleTo` to the unit test project. That allows a test to build
a `ComSession` and wrap a **managed stand-in** for the COM object:

```csharp
internal sealed class FakeComDocument : IComDocument, IComAnyObject
{
    public string Name { get; set; } = "Fake";
    ...
}
```

A `[ComImport]` interface can be implemented in managed code, so the whole
call chain is exercised without a COM server. The stand-in can be switched
into a failed state:

```csharp
document.Fail(new FakeComException(
    "The server is not available.",
    0x80010020,
    cause));
```

This is what makes the failure scenarios reproducible. A real server death
would require ending the CATIA process; the stand-in reproduces the same
observable behaviour without touching the user's session.

### What the unit tests cover

| Area | What is verified |
|---|---|
| Session lifetime | Double dispose is harmless; access after dispose throws `ObjectDisposedException`; dispose after a failure still works |
| Thread affinity | Access from another thread throws `InvalidOperationException`; the session constructor refuses a non-STA thread |
| Error contract | The HRESULT survives; the original exception survives as the inner exception; a failing object does not break the session |
| Missing objects | No active document and no document collection produce readable messages |
| Tree summary | Node, leaf, branch and depth counts; the root is counted; the signature is stable and changes with order, name, part number or revision |
| BOM grouping | Repeated references collapse into one line with a usage count; different revisions stay apart; the same instance name with different references stays apart; the root is not a line item; an unresolved reference keeps its own line |
| Reference tracking | The counters report every tracked reference, the collected ones and the compactions |
| Viewing | The viewpoint coordinates keep their three values; the camera moves and rotates with the given vector and angle; the six enumerations round-trip; the light source collection adds and removes |
| Topology | A boundary is read by its label, recognised as a face and as a planar face, and its origin and axes keep their three values |

## Integration tests

The integration tests drive a live CATIA session. They need a licensed
CATIA V5 installation with an open CATProduct document.

### The tests run sequentially

Every test in the assembly drives the same CATIA session, and CATIA is a
single threaded apartment. The assembly therefore disables test
parallelisation:

```csharp
[assembly: CollectionBehavior(DisableTestParallelization = true)]
```

Without it, one test class can change the active document or close a
document while another class is reading it. That produced four confusing
failures before the attribute was added.

### Preconditions

The tests that need a CATProduct fail with a clear message when the active
document is not one. xunit v2 cannot skip a test at runtime, so an
explicit failure is used instead of a silent pass.

### What the integration tests cover

| Test | What it verifies |
|---|---|
| `Connect_ExposesTheRunningApplication` | The caption and the document count are readable |
| `TwoSessions_StayIndependentAfterOneIsDisposed` | Two sessions, one disposed, the other still usable; the old document is rejected |
| `DisposedSession_RejectsDocumentProductAndCollectionAccess` | Document, product and collection access are all rejected after dispose |
| `Snapshot_StaysReadableAfterTheSessionEnds` | The snapshot survives the session and its summary is consistent |
| `Sessions_RejectAccessFromAnotherThread` | A session created on an STA thread refuses access from another thread |
| `AnIndexBelowOne_IsRejectedByTheSdk` | The managed index guard works |
| `AnOutOfRangeIndex_KeepsTheComHResult` | A real CATIA error keeps its HRESULT |
| `DocumentLifecycle_WorksOnTemporaryFiles` | Add, SaveAs, Open, Read, NewFrom, SaveAs and reopen, on temporary copies |
| `StepExport_WritesAFileFromATemporaryCopy` | The export produces a non-empty file |
| `ProductMetadata_CanBeWrittenAndReadBack` | The metadata setters round-trip |
| `InstanceDescription_IsOnlyWrittenOnAComponent` | `DescriptionInst` only applies to a component |
| `InstanceName_CanBeChanged` | The instance name setter works |
| `Components_CanBeAddedAndRemoved` | Components can be added and removed |
| `RepeatedReferences_AreCountedAsUsageAndAsOneReference` | Two instances of one reference produce one line with a usage count of 2 |
| `Catia_KeepsPartNumbersUniqueInADocument` | CATIA uniquifies part numbers and ignores a duplicate write |
| `Viewer3D_ReadsTheViewpointOfTheActiveViewer` | The origin, the sight and the up direction keep their three values; the limits and the modes are readable |
| `Viewer3D_WritesTheViewpointBackUnchanged` | The viewpoint setters round-trip |
| `Viewer3D_MovesAndRotatesTheCamera` | Translate and Rotate reach the viewer; the scene is framed again afterwards |
| `Document_ExposesItsCameras` | The camera collection of the document is readable and a camera can be created |
| `Shapes_ReturnTheirBoundariesByLabel` | The faces, edges and vertices of a shape are reachable by their label |
| `TheBox_ReturnsItsVerticesEdgesAndFaces` | A box reports eight vertices, twelve edges and six faces |
| `TheBox_ReportsTheGenericNamingLabelOfItsFaces` | The generic naming label of a face leads back to the boundary |
| `TheBox_ReturnsAReferenceToItsEdgeAndToItsFace` | A boundary can be referenced by its BRep name; CATIA answers with a normalised name |

### The CAD test data

Some tests need a part with a known geometry. The files live in a `cad`
folder that is **not** part of the repository. The folder is taken from
the `CADBRIDGE_TEST_DATA` environment variable and falls back to the
`cad` folder of the repository root.

| File | Content | Expected |
|---|---|---|
| `Box.CATPart` | A PartDesign body with a single pad, a 20 x 30 x 40 mm rectangular box | 8 vertices, 12 edges, 6 faces |
| `Cylinder.CATPart` | A PartDesign body with a single pad, a 30 mm diameter and 50 mm high cylinder | 2 vertices, 3 edges, 3 faces, one of them cylindrical |
| `Assembly.CATProduct` | The box, the cylinder and a second instance of the box | 4 nodes including the root, 3 instances, 2 references |

The rules for the files:

- The unit is the millimetre.
- The body is named `PartBody`, the sketch `Sketch.1` and the pad `Pad.1`.
- The part numbers are `BOX-001` and `CYL-001`.
- The assembly references its parts by a **relative** path, so the folder
  can be moved.

A test that does not find its file fails with a message that names the
folder it looked in. That is deliberate: a silent pass would hide a
missing test.

### Isolation

Every test that touches the session:

- writes only into a unique temporary directory that is removed afterwards,
- never writes to an existing file,
- closes its documents in a `finally` block, so a failing run leaves nothing
  open,
- asserts that the number of open documents is unchanged when it is done.

A test that needs an external source file takes it from the
`CADBRIDGE_STEP_SOURCE` environment variable, so no machine specific path
is stored in the repository.

## Running the tests

```powershell
# No CATIA needed.
dotnet test tests/CadBridge.Catia.UnitTests -c Release

# Needs a running CATIA with an open CATProduct.
dotnet test tests/CadBridge.Catia.IntegrationTests -c Release

# A single case.
dotnet test tests/CadBridge.Catia.IntegrationTests -c Release `
  --filter "FullyQualifiedName~DocumentLifecycle"
```

A build that produces the solution packages everything in one step:

```powershell
dotnet build CadBridge.slnx -c Release
dotnet pack src/CadBridge.Catia -c Release -o artifacts/packages
```

## A note on the test infrastructure

The integration project had never actually run a test. Its generated
`nuget.g.props` held the NuGet package root under `_NuGetPackageRoot`
instead of `NuGetPackageRoot`, so the `Microsoft.NET.Test.Sdk` import never
resolved, `IsTestProject` stayed empty, `OutputType` evaluated to `Library`
and the test platform was never copied to the output. `dotnet test` built
the project and exited quietly.

The project file was correct; only the stale `obj/` state was wrong. A
forced restore fixed it. Because `obj/` is ignored, the state does not travel
with the repository, but a fresh machine needs a `dotnet restore` before the
tests run.

## Read next

- [Lifecycle and errors](lifecycle-and-errors.md) — the behaviour the tests pin down
- [Overview](overview.md) — the library in one page
