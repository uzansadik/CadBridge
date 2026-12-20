---
lang: tr
---

# Ürün ağacı ve BOM

## Neden anlık görüntü

CATIA'nın ürün ağacı canlı COM nesnelerinden oluşur. Doğrudan gezmek
mümkündür ama üç sorun çıkar:

1. Ağacı gezen kod her zaman oturumun thread'inde çalışmalıdır.
2. Ağaç okunduktan sonra nesneler hâlâ yaşar ve COM referans sayacı şişer.
3. Ağacı saklamak, oturumun yaşam süresine bağlı olur.

Bu yüzden `GetTree()` **yönetilen bir anlık görüntü** üretir. Anlık görüntü:

- Yalnızca `string` ve `IReadOnlyList<ProductTreeNode>` alanları taşır.
- Hiçbir COM referansı içermez.
- Oturum kapandıktan sonra okunabilir.
- Herhangi bir thread'den okunabilir.

## Düğüm modeli

```csharp
public sealed record ProductTreeNode(
    string Name,                              // instance adı
    string PartNumber,                        // referansın parça numarası
    IReadOnlyList<ProductTreeNode> Children)
{
    public string Revision { get; init; } = string.Empty;  // referansın revizyonu
    public int ChildCount => Children.Count;
    public bool IsLeaf => Children.Count == 0;
}
```

`Name` **instance** adıdır ("Part1", "Şaft.1"), `PartNumber` ve `Revision`
**referans** ürünün kimlik bilgileridir.

## Referans ve instance ayrımı

Bu, modelin en önemli kavramı ve çoğu BOM hatasının kaynağıdır.

Bir CATIA montajında iki tür nesne vardır:

| Kavram | Ne | Örnek |
|---|---|---|
| **Referans** (master) | Tasarımın kendisi. Parça numarası, revizyon, geometri burada yaşar | "Şaft.1" referansı, revizyon A |
| **Instance** (occurrence) | Montajdaki bir kullanım yeri | "Şaft.1" instance'ı, konum X |

Aynı referans bir montajda **birden çok kez** kullanılabilir. Kütüphane bu
ayrımı şöyle taşır:

- `Product.Name` → instance adı
- `Product.PartNumber` → referansın parça numarası
- `Product.Revision` → referansın revizyonu
- `Product.ReferenceProduct` → referans ürünün kendisi
- `Product.Products` → bu instance'ın alt bileşenleri

Ağaç anlık görüntüsünde her düğüm bir **instance**'ı temsil eder ve
referansın kimliğini (`PartNumber`, `Revision`) taşır.

> Bir instance'ın altındaki alt bileşenler, o instance'ın kendi
> bileşenleridir. Bir instance'ın `Products` koleksiyonu, referansın ürün
> ağacını gösterir.

## Özet

`ProductTreeSummary` ağacın kararlı istatistiklerini verir:

```csharp
var summary = document.GetTree().Summarize();

summary.TotalNodeCount;          // kök dâhil düğüm sayısı
summary.LeafNodeCount;           // çocuğu olmayan düğüm sayısı
summary.BranchNodeCount;         // en az bir çocuğu olan düğüm sayısı
summary.MaxDepth;                // en derin düğümün derinliği, kök 0
summary.MaxChildCount;           // bir düğümün en geniş dalı
summary.UniquePartNumberCount;   // farklı parça numarası sayısı
summary.InstanceCount;           // kullanılan toplam instance, kök hariç
summary.UniqueReferenceCount;    // benzersiz referans sayısı
summary.BomEntries;              // gruplanmış BOM satırları
summary.Signature;               // ağacın SHA-256 imzası
```

### İmza

İmza, ağacın **sıralı içeriğinin** SHA-256 özetidir. Düğüm başına derinlik,
instance adı, parça numarası ve revizyon, satır sırasına göre yazılır.

İki okuma aynı ağacı ürettiyse imzalar eşittir. Sıra, hiyerarşi, ad, parça
numarası veya revizyon değişirse imza değişir. Bu, "montaj değişti mi"
sorusunu dosya yollarını karşılaştırmadan cevaplamak için kullanılır.

Ölçüm aracı bu imzayı her turun sonunda kontrol eder. İmzalar farklı çıkarsa
süre karşılaştırması geçersiz sayılır.

## BOM gruplama kuralı

Kural açıkça tanımlıdır ve `ProductTreeSummary.GroupingRule` sabitiyle de
yazılıdır:

> **Referans ürünün parça numarası ve revizyonu sırayla karşılaştırılır.
> Kök düğüm bir satır sayılmaz.**

```csharp
public sealed record ProductTreeBomEntry
{
    public string PartNumber { get; init; }
    public string Revision { get; init; }
    public int UsageCount { get; init; }              // kaç instance kullanıyor
    public IReadOnlyList<string> InstanceNames { get; init; }
}
```

Satırlar ağaçtaki **ilk görülme sırasına** göre dizilir, alfabetik değil.
Bu, çıktının ağacı izlemesini sağlar.

### Kullanım adedi ile benzersiz referans sayısı

Bu iki sayı farklı soruları cevaplar ve birbirine karıştırılmamalıdır:

| Soru | Sayaç | Örnek |
|---|---|---|
| "Montajda kaç parça var?" | `InstanceCount` | 1453 |
| "Montajda kaç farklı parça var?" | `UniqueReferenceCount` | 338 |
| "Bu parçadan kaç tane kullanılmış?" | `BomEntries[i].UsageCount` | 7 |

Bir BOM satırının kullanım adedi, o referansın montajdaki instance sayısıdır.
Aynı referansın iki instance'ı varsa **tek satırda** ve kullanım adedi 2 ile
görünür.

## Revizyonun maliyeti

Ağaç anlık görüntüsü referansın revizyonunu taşır. Bu, ağaç başına düğüm
başına bir COM çağrısı demektir.

Ölçülen sonuç (1454 düğümlük montaj):

| Gösterge | Değer |
|---|---|
| Ek COM çağrısı | 1454 |
| Ek COM süresi | 1200 ms, çağrı süresinin %7,3'ü |
| Ek ayrılan bellek | 179 200 bayt (%8,3) |

Bu nedenle `GetTree` bir bayrak overload'ı sunar:

```csharp
// Revizyon okunur. BOM, aynı parça numarasının farklı revizyonlarını ayırır.
var full = document.GetTree();

// Revizyon okunmaz. Ağaç okuması %7 hızlanıyor ama BOM artık aynı
// parça numarasının farklı revizyonlarını ayıramaz.
var fast = document.GetTree(includeRevision: false);
```

Varsayılan `GetTree()` revizyonu okur. Çünkü doğru bir BOM, revizyon
ayrımı olmadan üretilemez: aynı parça numarasının iki farklı revizyonu
tek satırda birleşir.

## Ölçülmüş CATIA davranışları

Ağacı ve BOM'u etkileyen iki davranış testlerle sabitlenmiştir.

### Parça numarası belge içinde benzersizdir

`AddNewProduct` verilen parça numarasını kullanmaz, belge içinde benzersiz
bir numara üretir. İkinci bir ürün "SAME-PN" istenildiğinde "SAME-PN1"
alır. Alınmış bir numarayı sonradan yazmak sessizce yok sayılır.

Sonuç: **aynı belgede aynı parça numarası, farklı revizyonlu iki referans
kurulamaz.** Bu senaryo kural düzeyinde birim testiyle doğrulanır, ancak
canlı CATIA'da kurulamaz. Böyle bir montaj ancak dosyalar CATIA dışından
düzenlenerek oluşturulabilir.

### Instance açıklaması yalnızca bileşende vardır

`Product.DescriptionInst` bir instance'ın açıklamasıdır. Kök üründe bir
instance yoktur ve alan boş kalır; yazma etkisizdir. `DescriptionRef`
ise referansın açıklamasıdır ve kök üründe de yazılabilir.

## Boş veya çözümlenemeyen referanslar

Bir instance'ın referansı çözümlenemiyorsa (boş parça numarası) gruplama
kuralı onu kendi satırında tutar. Bu, kurallar düzeyinde birim testiyle
doğrulanmıştır; canlı CATIA'da çözümlenemeyen bir referans kurmak
mümkün olmadığı için entegrasyon testiyle doğrulanmamıştır.

## Sonraki okuma

- [Ölçüm ve performans](measurement-and-performance.md) — ağaç okuma süresi neden bu kadar
- [Kullanım rehberi](usage-guide.md) — bu API'yi nasıl kullanacaksınız
