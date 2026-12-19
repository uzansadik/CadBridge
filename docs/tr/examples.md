# Kullanım örnekleri

Bu belgedeki örnekler kopyalanıp doğrudan çalıştırılabilir. Çıktılar
gerçek bir CATIA V5 B32 oturumundan alınmıştır.

> **Kimlikler maskelenmiştir.** Belge, parça ve instance adları
> `<...>` ile değiştirilmiştir. Sayaçlar, yapı, sıra ve çıktı biçimi
> gerçektir.

Örneklerin arkasındaki program `samples/CadBridge.Catia.ConsoleSample`
içindedir. `--demo` bayrağıyla kendisi de bu turu yapar:

```powershell
CadBridge.ConsoleSample.exe --demo
```

## Tam bir program

```csharp
using CadBridge.Catia;
using CadBridge.Catia.Products;

// STA thread üzerinde çalışır.
ProductTreeNode snapshot;

using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument;

    if (!document.IsAssemblyDocument())
    {
        Console.WriteLine("Açık belge bir CATProduct değil.");
        return;
    }

    snapshot = document.AsProductDocument().GetTree();
}

// Oturum kapandı. Anlık görüntü hâlâ okunabilir.
Console.WriteLine(snapshot.PartNumber);
```

## Örnek 1 — Ağacı okumak ve özetlemek

```csharp
var summary = document.AsProductDocument()
    .GetTree()
    .Summarize();

Console.WriteLine(summary.TotalNodeCount);         // kök dâhil düğüm
Console.WriteLine(summary.LeafNodeCount);          // çocuğu olmayan düğüm
Console.WriteLine(summary.MaxDepth);               // kök 0
Console.WriteLine(summary.InstanceCount);          // kullanılan instance
Console.WriteLine(summary.UniqueReferenceCount);   // benzersiz referans
Console.WriteLine(summary.Signature);              // ağacın SHA-256 imzası
```

Çıktı:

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

Ağacın ilk düğümleri:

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

## Örnek 2 — BOM üretmek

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

Çıktı:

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

### Çıktıdan çıkarılacak dersler

**Instance adları benzersiz değildir.** Yukarıdaki iki satırda aynı instance
adı altı ve on kez geçiyor. Bu, CATIA'da instance adının garanti
edilmediği anlamına gelir. Instance adını benzersiz anahtar olarak
kullanmayın; gruplama anahtarı **parça numarası ve revizyondur**.

**`Distinct part nos.` ile `Unique references` farklı kapsamdadır.**
`UniquePartNumberCount` kökü de sayar, `UniqueReferenceCount` saymaz; kök
bir BOM satırı değildir. Yukarıdaki örnekte fark bir: 338 parça numarası,
337 referans.

## Örnek 3 — Bir parçanın gövdeleri, şekilleri ve parametreleri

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

Çıktı:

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

Parametre değerleri birimleriyle gelir ("0mm"), eksen yönü parametreleri
salt okunurdur.

## Örnek 4 — Seçim

```csharp
var selection = document.Selection;

Console.WriteLine($"{selection.Count} elements");

foreach (var element in selection)
{
    Console.WriteLine(element.Name);
}
```

Çıktı:

```
0 elements
```

Seçim boşsa çıktı bu. `Selection.Clear()` seçimi temizler.

## Örnek 5 — Bir şeklin topolojisi

Parça servisleri bir gövdenin yüz, kenar ve köşelerini sıralar. Bir sınırın
etiketi `Face1` değil, genel adlandırma etiketidir ve `GetBoundary` tam olarak
bu etiketi bekler.

```csharp
var part = document.AsPartDocument().Part;

var body = part.Bodies.Item(1);

var services = part.PartServices;

var faces = services.GetSubElements(body, SubElementDimension.Face);

Console.WriteLine($"{faces.Count} yüz");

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

`AsFace()`, `AsEdge()` ve `AsVertex()` sınır başka bir türdeyse `null`
döndürür. Yukarıdaki null denetimleri olağan durumdur, istisna değil.

Örnek program aynı turu çalıştırır:

```powershell
CadBridge.ConsoleSample.exe --demo-topology
```

## Örnek 6 — Üç boyutlu görüntüleyici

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

// Kamerayı taşı. Bu yalnızca görünümü değiştirir.
viewer3D.Translate(new[] { 10.0, 0.0, 0.0 });
viewer3D.Rotate(new[] { 0.0, 0.0, 1.0 }, 45.0);
```

Örnek program aynı turu çalıştırır:

```powershell
CadBridge.ConsoleSample.exe --demo-viewing
```

## Örnek 7 — Ölçüm aracı

```powershell
CadBridge.ConsoleSample.exe --benchmark --profile
```

Çıktı:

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

## Örnek 8 — Hata yakalama

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    // HRESULT ve asıl exception korunur.
    Console.WriteLine(ex.HResult);
}
```

Aktif belge yoksa:

```
There is no active CATIA document.
```

Bu, `ArgumentNullException` yerine verilen açıklayıcı mesajdır.

## Örnek 9 — Ölü bir nesneyle başa çıkmak

```csharp
using (var catia = CatiaApplication.Connect())
{
    var document = catia.ActiveDocument;

    var snapshot = document.AsProductDocument().GetTree();

    // Oturum dispose edildi.
}

try
{
    _ = document.Name;
}
catch (ObjectDisposedException)
{
    Console.WriteLine("Oturum kapandı, erişim reddedildi.");
}
```

Çıktı:

```
Oturum kapandı, erişim reddedildi.
```

## Sonraki okuma

- [Kullanım rehberi](usage-guide.md) — API'nin tamamı
- [Ürün ağacı ve BOM](product-tree-and-bom.md) — gruplama kuralının gerekçesi
- [Ölçüm ve performans](measurement-and-performance.md) — sayıların anlamı
