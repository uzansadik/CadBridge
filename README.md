# CadBridge.Catia

A strongly typed CATIA V5 automation library
for modern .NET applications.

## Features

- Native COM interoperability
- Strongly typed API
- No external CATIA Interop DLL dependencies
- Modern .NET support

| Area | What it covers |
|---|---|
| Product tree | A managed snapshot of the assembly, tree statistics and a grouped bill of material |
| Documents | Open, add, read, derive, save, export to STEP, close |
| Parts | Bodies, hybrid bodies, shapes, axis systems, origin elements, parameters, relations, selection |
| Geometry | Sketches, constraints, two dimensional geometry, the PartDesign shape factory |
| Topology | The faces, edges and vertices of a shape, addressed by their label |
| Analysis | Mass, volume, wet area, gravity centre and the inertia matrix |
| Viewing | Windows, viewers, three dimensional viewers, viewpoints, cameras, light sources, image capture |

## Requirements

- Windows
- .NET 10
- Installed and properly licensed CATIA V5

## Usage

```csharp
using CadBridge.Catia;
using CadBridge.Catia.Products;

// On an STA thread with a CATProduct open.
ProductTreeNode snapshot;

using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument.AsProductDocument();

    snapshot = document.GetTree();
}

Console.WriteLine(snapshot.PartNumber);
```

The snapshot is a managed copy. It stays readable after the session ends
and never exposes live COM objects.

## Threading

CATIA is a single threaded apartment. A session must be created and used
on a single STA thread, and the library verifies this on every access.

```csharp
var thread = new Thread(() =>
{
    using var catia = CatiaApplication.Connect();

    var document = catia.ActiveDocument.AsProductDocument();

    snapshot = document.GetTree();
});

thread.SetApartmentState(ApartmentState.STA);
thread.Start();
thread.Join();

// The snapshot is managed data and can be read from any thread.
Console.WriteLine(snapshot.PartNumber);
```

Thread pool threads are MTA, so `await Task.Run(() => CatiaApplication.Connect())`
fails with "CATIA sessions must be created on an STA thread." Run the CATIA
work on a dedicated STA thread and keep only the managed snapshot outside it.

## Documentation

The full documentation is published at
**[uzansadik.github.io/CadBridge](https://uzansadik.github.io/CadBridge)**,
with a [Türkçe sürümü](https://uzansadik.github.io/CadBridge/tr/).

| Document | Contents |
|---|---|
| [Overview](docs/overview.md) | Purpose, layers and design decisions |
| [The COM layer](docs/com-interop.md) | Type libraries, DISPIDs, apartment rules, session lifetime |
| [Product tree and BOM](docs/product-tree-and-bom.md) | Snapshot model, reference versus instance, grouping rule |
| [Measurement and performance](docs/measurement-and-performance.md) | The measurement tool, profile results, optimization evidence |
| [Lifecycle and errors](docs/lifecycle-and-errors.md) | Dispose rules, failure scenarios, the HRESULT contract |
| [Usage guide](docs/usage-guide.md) | Getting started, threading rules, API summary |
| [Examples](docs/examples.md) | Runnable examples with the real output of each one |
| [Testing strategy](docs/testing.md) | Unit and integration tests, isolated failure simulation |

## Development Status

Currently under active development.

## License

MIT. See [LICENSE](LICENSE).

CATIA is a product of Dassault Systemes. This library is not made by or
affiliated with Dassault Systemes, and the MIT license covers only the
code of this library. It contains no CATIA binary, type library or
documentation. A licensed CATIA V5 installation is required to use it.

The library declares the COM interfaces of CATIA by hand. Distributing
those declarations is a matter for the license agreement of the person
who publishes the package.