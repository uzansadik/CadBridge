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

## Development Status

Currently under active development.

## License

MIT. See [LICENSE](LICENSE).