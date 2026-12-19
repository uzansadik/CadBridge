# Lifecycle and errors

## The lifetime rules

The library enforces four rules. A consumer that follows them never has to
think about COM lifetime again.

| Rule | Reason |
|---|---|
| Create a session on an STA thread | CATIA is a single threaded apartment |
| Use a session only on the thread that created it | COM apartments are not reentrant |
| Do not carry live wrappers outside that thread | The snapshot exists for exactly this |
| Dispose the session when done | It releases the COM references it created |

### What dispose does

`Dispose` on a session:

- clears every tracked reference and releases the COM references,
- invalidates every wrapper created from that session,
- makes any further access fail with `ObjectDisposedException`.

### What dispose does not do

`Dispose` does **not**:

- close CATIA,
- close open documents,
- close a window or a workbench,
- modify the document that was open.

A consumer that wants CATIA to exit calls `Quit()` explicitly:

```csharp
using var catia = CatiaApplication.Connect();

// ... work ...

catia.Quit();   // closes CATIA, then disposes the session
```

## Errors

### What is preserved

COM errors are not rewritten. The HRESULT and the original exception reach
the caller unchanged:

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    ex.HResult;        // preserved
    ex.InnerException; // preserved
}
```

The same holds when the error is wrapped: `CatiaConnectionException` carries
the original cause as its `InnerException`, so the HRESULT is still
reachable.

### The failure catalogue

| Situation | What happens | Where it is verified |
|---|---|---|
| No active document | `InvalidOperationException`: *"There is no active CATIA document."* | Unit and integration |
| No document collection | `InvalidOperationException`: *"CATIA did not return a document collection."* | Unit |
| Index below one | `ArgumentOutOfRangeException` | Unit and integration |
| Index beyond the end | `COMException` with CATIA's HRESULT | Integration |
| Access after dispose | `ObjectDisposedException` | Unit and integration |
| Access from another thread | `InvalidOperationException` | Unit and integration |
| Closed document | `COMException` with `RPC_E_DISCONNECTED` (0x80010108) | Unit |
| Lost connection | `COMException`, HRESULT and inner exception preserved | Unit |
| One object fails | The rest of the session keeps working | Unit |
| Dispose after a failure | The session still disposes cleanly | Unit |

### Two messages that were worth adding

`ActiveDocument` and `Documents` used to fail with an
`ArgumentNullException` when CATIA returned no object. That exception does
not tell the user what happened. Both now report the situation in words:

```
There is no active CATIA document.
CATIA did not return a document collection.
```

### A session survives a failing object

A COM call that fails does not poison the session. The failing object
reports the error, the rest of the session keeps working and the session can
still be disposed. This is verified in the unit tests: one object is put
into a failed state, the error is observed on that object, and the
application's other properties are read afterwards without trouble.

## Simulating failures without a CATIA session

A connection loss, a closed document or a dead server are hard to reproduce
against a running CATIA without disturbing it. The library therefore
simulates them with a **managed stand-in** for the COM object.

The stand-in lives in the unit test project and implements the same COM
contract as the real object. It can be switched into a failed state:

```csharp
document.Fail(new FakeComException(
    "The server is not available.",
    0x80010020,
    cause));
```

With it, the tests verify that:

- the HRESULT survives,
- the original exception survives as the inner exception,
- the session stays usable,
- the session still disposes.

The user session is never touched, which is what makes these scenarios
reproducible at all. A real server death was deliberately **not** reproduced:
it would require ending the CATIA process.

Two behaviours were measured against a live CATIA session and are verified
there instead:

- **A real COM error keeps its HRESULT.** Asking for a document that does
  not exist produces a genuine CATIA error whose HRESULT reaches the caller
  unchanged.
- **A closed document reports `RPC_E_DISCONNECTED`.** The document
  lifecycle test closes a document and then reads it.

## The document lifecycle in a live session

The lifecycle test exercises the document operations against temporary
copies:

```
Add("Product") -> SaveAs -> Close
Open -> Close
Read -> Close
NewFrom -> SaveAs -> Close
Open(copy) -> Close
ExportData -> Close
```

Everything is written into one unique temporary directory that is removed
afterwards. No existing file is touched. The test asserts that the number of
open documents is the same before and after, and it closes its documents in
a `finally` block so that a failing run does not leave anything open.

### A format detail that is easy to get wrong

CATIA V5 B32 accepts **`"stp"`** as the `ExportData` format and rejects
**`"STEP"`** with *"The method ExportData failed"*. The format name is
independent of the file extension. The finding is part of the
`ExportData` documentation.

The first attempt blamed the missing geometry of the exported document. That
was wrong: the test exported a product it had created itself, with no
geometry at all, and the export produced a valid file. The format name was
the only cause.

## Read next

- [The COM layer](com-interop.md) — the session internals
- [Usage guide](usage-guide.md) — how to put this together
