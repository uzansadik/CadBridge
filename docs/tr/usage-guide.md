# Kullanım rehberi

## Hızlı başlangıç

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

Anlık görüntü yönetilen bir kopyadır. Oturum bittikten sonra okunabilir
ve hiçbir zaman canlı bir COM nesnesi göstermez.

## Thread kuralları

CATIA tek iş parçacıklı bir apartment'ta çalışır. Bir oturum tek bir STA
thread'de oluşturulmalı ve kullanılmalıdır; kütüphane her erişimde bunu
denetler.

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

// Anlık görüntü yönetilen veridir ve her thread'den okunabilir.
Console.WriteLine(snapshot.PartNumber);
```

Thread pool thread'leri MTA'dır, bu yüzden şu desen başarısız olur:

```csharp
// "CATIA sessions must be created on an STA thread."
await Task.Run(() => CatiaApplication.Connect());
```

Kütüphane bir async katman sağlamaz. Ölçüm bunun makul olduğunu gösterdi:
bağlantı 0,52 ms sürerken ağaç okuması 12–20 s sürüyor. Yani bir dispatcher
beklemeyi ortadan kaldırmaz; yalnızca bir taşıma katmanı ve COM çağrısını
zaten kesemeyeceğiniz bir iptal kural kümesi ekler. CATIA işini kendi STA
thread'inde çalıştırın ve thread dışına yalnızca yönetilen anlık görüntüyü
çıkarın.

## Belgeler

```csharp
using var catia = CatiaApplication.Connect();

var documents = catia.Documents;

Console.WriteLine(documents.Count);

// Var olan bir dosyayı aç.
var opened = documents.Open(@"C:\Projects\Assembly.CATProduct");

// Dosyayı oturuma eklemeden oku.
var read = documents.Read(@"C:\Projects\Assembly.CATProduct");

// Yeni boş bir ürün oluştur.
var created = documents.Add("Product");

created.SaveAs(@"C:\Projects\New.CATProduct");

// Var olan bir dosyadan yeni bir belge türet.
var derived = documents.NewFrom(@"C:\Projects\Assembly.CATProduct");

// Nötr bir formata aktar. CATIA V5 B32, STEP için "stp" kabul eder.
derived.ExportData(@"C:\Projects\Export.step", "stp");

derived.Close();
```

CATIA'da aktif belge yokken `ActiveDocument` `InvalidOperationException`
fırlatır.

## Ürünler

```csharp
var product = catia.ActiveDocument.AsProductDocument().Product;

Console.WriteLine(product.PartNumber);
Console.WriteLine(product.Revision);

// Referans ürün, parçanın kimliğini taşır.
Console.WriteLine(product.ReferenceProduct.PartNumber);

// Bu instance'ın çocukları.
foreach (var child in product.Products)
{
    Console.WriteLine($"{child.Name} ({child.PartNumber})");
}
```

### Metadata yazma

Ürün metadata'sı yazılabilir. DISPID'ler CATIA V5 B32 tip kitaplığına karşı
doğrulanmıştır.

```csharp
product.PartNumber = "SHAFT-001";
product.Revision = "B";
product.Nomenclature = "Shaft assembly";
product.Definition = "Main drive shaft";
product.DescriptionRef = "Reference description";
product.DescriptionInst = "Instance description";
```

İki davranışı bilmek gerekir:

- `DescriptionInst` bir **instance**'ın açıklamasıdır. Kök üründe boş kalır
  ve yazma etkisizdir.
- Parça numaraları **belge içinde benzersizdir**. CATIA numarayı
  benzersizleştirir ve çakışan bir yazmayı sessizce yok sayar.

### Bileşen ekleme ve kaldırma

```csharp
var products = product.Products;

// Yeni, boş bir ürün.
var added = products.AddNewProduct("CHILD-PN");

// Aynı referans ürünün ikinci instance'ı.
products.AddComponent(added.ReferenceProduct);

// Bir tabanlı indeks veya instance adıyla kaldır.
products.Remove(1);
products.Remove("Child.1");
```

## Ağacı okumak

```csharp
var tree = catia.ActiveDocument.AsProductDocument().GetTree();

var summary = tree.Summarize();

Console.WriteLine(summary.TotalNodeCount);
Console.WriteLine(summary.MaxDepth);
Console.WriteLine(summary.Signature);
```

### Ağacı gezmek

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

### BOM üretmek

```csharp
foreach (var line in summary.BomEntries)
{
    Console.WriteLine(
        $"{line.PartNumber} rev {line.Revision} " +
        $"x{line.UsageCount} " +
        $"({string.Join(", ", line.InstanceNames)})");
}
```

Gruplama kuralı, referans ürünün parça numarası ve revizyonudur ve ordinal
karşılaştırılır. Kök bir satır sayılmaz. Ayrıntı için
[BOM belgesine](product-tree-and-bom.md) bakın.

### Revizyonu atlamak

```csharp
// Yaklaşık %7 hızlı, ama BOM artık revizyonları ayıramaz.
var fast = catia.ActiveDocument
    .AsProductDocument()
    .GetTree(includeRevision: false);
```

## Ölçüm aracı

Örnek program aynı zamanda ölçüm aracıdır.

```powershell
# Zamanlama, bellek ve çağrı bazlı profil.
CadBridge.ConsoleSample.exe --benchmark --profile

# Senaryo başına on tur, profil için üç tur.
CadBridge.ConsoleSample.exe --benchmark --profile `
  --iterations 10 --profile-iterations 3

# Yalnızca ikinci senaryo.
CadBridge.ConsoleSample.exe --benchmark --scenario b

# Raporu başka bir yere yaz.
CadBridge.ConsoleSample.exe --benchmark --output C:\Temp\bench
```

Rapor varsayılan olarak `artifacts/benchmarks` altına JSON ve CSV olarak
yazılır.

## Tip kitaplığı okuyucu

```powershell
CadBridge.ConsoleSample.exe --type-lib `
  "C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\PSTypeLib.tlb" `
  --interface Product
```

`--interface` verilmezse dosyadaki tip kitaplıklarını listeler. Okuyucu
OleView'ın scriptable hâlidir ve bir COM sözleşmesine üye eklemeden önce
DISPID aramak için önerilen yoldur.

## Bilinen sınırlar

| Sınır | Not |
|---|---|
| Async katman yok | Yukarıdaki thread bölümüne bakın |
| Ağaç varsayılan olarak revizyonu taşır | `includeRevision: false` ile kapatılır |
| Canlı koleksiyon sıralaması kırılgan | Belgeler `Documents` sıralanırken kapatılırsa sıralama alttaki COM hatasıyla başarısız olur |
| Parça geometrisi API'si yok | `Bodies` ve `HybridBody` henüz uygulanmadı |
| Yalnızca Windows | `net10.0-windows`, CATIA da yalnızca Windows'ta çalışır |
| CATIA kurulumu gerekir | Her işlem canlı bir CATIA oturumunu sürer |

## Sonraki okuma

- [Yaşam döngüsü ve hatalar](lifecycle-and-errors.md) — işler başarısız olduğunda ne olur
- [Test stratejisi](testing.md) — davranış nasıl doğrulanıyor
