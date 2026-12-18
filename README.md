# CadBridge.Catia

A strongly typed CATIA V5 automation library
for modern .NET applications.

## Features

- Native COM interoperability
- Strongly typed API
- No external CATIA Interop DLL dependencies
- Modern .NET support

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

## Development Status

Currently under active development.

## License

MIT. See [LICENSE](LICENSE).