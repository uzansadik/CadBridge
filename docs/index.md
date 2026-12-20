# CadBridge.Catia Documentation

This folder holds the documentation for CadBridge.Catia: what the library
does, how it works, and which measurements its behaviour is based on. The
documents build on each other, so reading them in order is the best route.

**Türkçe sürüm:** [Türkçe belgeler](tr/index.md)

> **The measurements in these documents** were taken against a real CATIA V5
> B32 session. They contain structural information only: node counts and
> durations. No customer file, part name or file path is included.

## What CadBridge.Catia is

CadBridge.Catia is a dependency-free C# library for automating CATIA V5 from
.NET applications. There is no official .NET interop assembly for CATIA V5,
no `dynamic`, and no code generation from the type library. The COM contracts
are written by hand and exposed through a strongly typed public API.

The library addresses two problems:

1. **Bringing CATIA's COM world into a manageable one.** Session lifetime,
   thread affinity and error semantics are defined inside the library, so a
   consumer does not have to reinvent them.
2. **Not carrying live COM objects around.** Reading a product tree produces
   a managed snapshot. The snapshot holds no COM reference, stays readable
   after the session ends, and can be used from any thread.

## Documents

| Document | Contents |
|---|---|
| [Overview](overview.md) | Purpose, layers and design decisions |
| [The COM layer](com-interop.md) | Type libraries, DISPIDs, apartment rules, session lifetime |
| [Product tree and BOM](product-tree-and-bom.md) | Snapshot model, reference versus instance, grouping rule |
| [Measurement and performance](measurement-and-performance.md) | The measurement tool, profile results, optimization evidence |
| [Lifecycle and errors](lifecycle-and-errors.md) | Dispose rules, failure scenarios, the HRESULT contract |
| [Usage guide](usage-guide.md) | Getting started, threading rules, API summary, the measurement tool |
| [Examples](examples.md) | Runnable examples with the real output of each one |
| [Testing strategy](testing.md) | Unit and integration tests, isolated failure simulation |

## Project state and roadmap

These two documents are the working notes of the development process and
track its progress. They stay in the repository and are not part of the
published site:

- [Project state](https://github.com/uzansadik/CadBridge/blob/main/docs/PROJECT_STATE.md)
- [Roadmap](https://github.com/uzansadik/CadBridge/blob/main/docs/ROADMAP.md)

## Where the code lives

| Path | Contents |
|---|---|
| `src/CadBridge.Catia` | The library. Hand written COM contracts under `Interop/Interfaces`, session and reference management under `Interop`, public wrappers under `Documents` and `Products` |
| `samples/CadBridge.Catia.ConsoleSample` | The sample program and the measurement tool. Measurement under `Benchmark`, the type library reader under `Diagnostics` |
| `tests/CadBridge.Catia.UnitTests` | Tests that need no CATIA installation |
| `tests/CadBridge.Catia.IntegrationTests` | Tests that run against a live CATIA session |
| `artifacts/benchmarks` | JSON and CSV output of the measurement runs |

## At a glance

| Topic | Value |
|---|---|
| Target runtime | .NET 10, `net10.0-windows` |
| Package | `CadBridge.Catia`, version `0.1.0-alpha.1` |
| External dependencies | None |
| License | MIT |
| Measured tree read | Median 12.7 s to 17.0 s for an assembly of 1454 nodes |
| Where the time goes | 99.97 % inside CATIA's IDispatch calls |
| Unit tests | 65 |
| Integration tests | 41 |
