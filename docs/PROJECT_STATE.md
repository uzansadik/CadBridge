# CadBridge.Catia | Proje durumu

19 Aralık 2026 tarihli konuşma devri. Kaynak depo bu belge hazırlanırken incelendi. Durum, depodaki koddan, konsol çıktısından ve `artifacts/benchmarks/` altındaki rapor dosyalarından derlendi.

## En son nerede kaldık?

Yol haritasının 1. adımı uygulandı. ConsoleSample'a `--benchmark` modu eklendi ve ölçüm 19 Aralık 2026 01:19 (yerel) tarihinde çalışan CATIA V5 B32 oturumunda 1 ısınma ve senaryo başına 10 ölçümle alındı. İki senaryo da aynı ağacı üretti, karşılaştırma geçerli.

Ölçüm sonucu: `GetTree` medyanı 12,68 s (senaryo A), 12,99 s (senaryo B). Ağaç 1454 düğüm, 1251 yaprak, 203 ara düğüm, en büyük derinlik 5, en geniş dal 77 çocuk, 338 farklı parça numarası içeriyor. Bağlantı süresi 0,52 ms medyan, yani ağaç okumanın maliyeti ihmal edilebilir. `GetTree` başına 2,32 MB yönetilen bellek ayrıldı. Yönetilen yığın ve istemci özel baytlarında tur tur artan bir yük görünmedi.

Sıradaki iş, 12,7 saniyelik sürenin kaynağını ölçmek. Mevcut kanıt, sürenin büyük kısmının yönetilen tarafın ayırma maliyetinden değil, CATIA içindeki IDispatch işlemlerinden geldiğini gösteriyor; bu bir varsayımdır ve ayrı ölçümle doğrulanmalıdır.

Depo 19 Aralık 2026'da `https://github.com/uzansadik/CadBridge` adresine public olarak push edildi. MIT lisansı, `Copyright (c) 2026 Sadık Uzan`. Başlangıç commit'i `3a1b0f4`, dal `main`. Artık sürüm karşılaştırması commit kimliği üzerinden yapılabilir.

## Ürün ağacı performans ölçümü

| Alan | Değer |
|---|---|
| Tarih | 19 Aralık 2026, 01:19 yerel saat |
| Commit | Ölçüm anında git deposu yoktu, rapor `commit` alanı "unavailable (not a git repository)" olarak yazıldı. Ölçülen SDK kaynak kodu bugünkü haliyle aynıdır. Ölçümden sonra yalnızca örnek programın hata yönetimi ve konsol biçimlendirmesi ile paket metadata'sı değişti; ölçülen bölge olan `GetTree` çağrısı değişmedi. Sürüm karşılaştırması için başlangıç commit'i `3a1b0f4` olarak sabitlendi |
| SDK | 11.0.101, hedef net10.0-windows, çalışma zamanı .NET 10.0.16 |
| İşlem mimarisi | X64, RID win-x64 |
| CATIA | CNEXT.exe, kurulum yolundan çıkarılan sürüm belirteci B32 |
| Ölçülen belge | CATProduct. Belge adı ve dosya yolu rapora yazılmadı |
| İzlenen process | Yalnızca istemci (CadBridge.ConsoleSample). CATIA process belleği ölçülmedi |
| Tur sayısı | Senaryo A ve B için 1 ısınma ve 10 ölçüm |
| Komut | `CadBridge.ConsoleSample.exe --benchmark` |
| Rapor | `artifacts/benchmarks/benchmark-2026-12-18T22-19-42Z.json` ve `.csv` |

| Senaryo | GetTree medyan | min | maks | Ort. | Bağlantı medyan | Tur süresi medyan |
|---|---|---|---|---|---|---|
| A (tek bağlantı) | 12684 ms | 11834 ms | 18984 ms | 13907 ms | Yok | Yok |
| B (tur başına bağlantı) | 12988 ms | 11545 ms | 18565 ms | 14049 ms | 0,52 ms | 13004 ms |

| Tur özeti | Değer |
|---|---|
| Toplam düğüm (kök dâhil) | 1454 |
| Yaprak | 1251 |
| Ara düğüm | 203 |
| En büyük derinlik | 5 |
| En geniş dal | 77 çocuk |
| Farklı parça numarası | 338 |
| Ağaç imzası (SHA-256) | 172F71CA52E74DDA580813F709C882C872D14832FEBE3F4644CB4559C73C25D3 |
| `GetTree` başına ayrılan bellek | Medyan 2328924 B (A), 2586968 B (B) |
| Yönetilen yığın (tur sonu) | 2,0 MB ile 13,8 MB arasında salındı |
| İstemci özel baytları (tur sonu) | 39,5 MB ile 70,2 MB arasında salındı |

Tüm 20 turun imzası aynıdır. A ve B senaryoları aynı ağacı üretti. Bu nedenle süre karşılaştırması geçerli kabul edildi.

Ölçüm sınırları raporda `settings.measuredRegion` ve `settings.allocationRegion` alanlarıyla yazılıdır. Süre yalnızca `ProductDocument.GetTree()` çağrısını sarar. Özet hesabı, konsol yazımı ve dosya yazımı ölçülen bölgenin dışındadır. Zorla GC çalıştırılmamıştır. Ağaçlar turdan turra saklanmaz, yalnızca sayısal özet tutulur.

### Beklenmeyen bulgu

`GetTree` süresi düğüm başına yaklaşık 8,7 ms ile yüksek. Yönetilen tarafın tur başına ayırdığı 2,32 MB ve 1454 düğümlük ağacın yönetilen maliyeti, 12,7 saniyelik sürenin küçük bir kısmını oluşturur. Düğüm başına yapılan IDispatch çağrı sayısı (Name, ReferenceProduct, PartNumber, Products, Count, Item) düşünüldüğünde maliyetin CATIA tarafında olduğu görünüyor. Bu henüz ölçülmedi; 1. adımın sonraki turunda ayrı ölçülmeli.

Bellek tarafında `ComSession.Track` her wrapper için bir `WeakReference` üretip oturum düzeyinde bir listeye ekliyor. 1454 düğümlük ağaçta düğüm başına birden fazla wrapper izlendiği için tur başına on binlerce iz kaydı birikiyor. Bu mekanizma hem ayrılan baytların hem de yönetilen yığının ana kaynağı olabilir. Etkisi ölçülmedi.


## Dizinler ve ortam

- Proje kökü örneği `C:\Project\CadBridge`. Solution `CadBridge.slnx` olarak mevcut. CLI kaydında SDK 11.0.101, hedef ise net10.0-windows. ConsoleSample için x64 ve STAThread kullanıldı.
- Çalışma ağacı 19 Aralık 2026'da git deposu olarak başlatıldı ve `https://github.com/uzansadik/CadBridge` adresine **public** olarak push edildi. Lisans MIT, telif `Copyright (c) 2026 Sadık Uzan`. Başlangıç commit'i `3a1b0f4`, dal `main`. Makineye özel `.claude/settings.local.json` kullanıcının global gitignore kuralıyla dışarıda bırakıldı ve yayımlanmadı.
- `src/CadBridge.Catia/` tek SDK projesi. `Interop/Interfaces/` altında ICom* sözleşmeleri, `Interop/` altında NativeMethods, ComRuntime, ComSession, ComReference<T> ve IComReference bulunuyor.
- `CatiaApplication.cs`, `CatiaObject.cs`, `Collections/CatiaCollection.cs`, `Documents/{Document,DocumentCollection,ProductDocument}.cs`, `Products/{Product,ProductCollection,ProductTreeNode,ProductTreeSummary,ProductTreeExtractor}.cs` ve `Exceptions/CatiaConnectionException.cs` kullanılan sınıflar.
- `samples/CadBridge.Catia.ConsoleSample/Benchmark/` altında ölçüm aracı: `BenchmarkOptions`, `BenchmarkCommandLine`, `BenchmarkReport`, `BenchmarkRunner`, `BenchmarkReportWriter` ve `RepositoryLocator`.
- Yerel NuGet paketi oluştu. Önerilen ilk sürüm 0.1.0-alpha.1. README proje kökünde. XML dokümantasyonu ve .snupkg planlandı. CI, test kapsamı, paket adı müsaitliği ve lisans doğrulanmadı. NuGet.org yayını kaydı yok.
- CATIA B32 TLB kökü `C:\Program Files\Dassault Systemes\B32\win_b64\code\bin`. INFITF dosyası InfTypeLib.tlb, ProductStructureTypeLib dosyası PSTypeLib.tlb. Windows SDK OleView ile File → View TypeLib kullanılabilir.

## Mevcut kullanım

```csharp
using CadBridge.Catia;
using CadBridge.Catia.Products;

// STA thread üzerinde ve bir CATProduct açıkken
ProductTreeNode snapshot;
using (var app = CatiaApplication.Connect())
{
    var document = app.ActiveDocument.AsProductDocument();
    snapshot = document.GetTree();
}
Console.WriteLine(snapshot.PartNumber);
```

Session sonrasında snapshot okunabilmeli. Canlı Document, Product ve koleksiyonlara erişim engellenmeli. GetTree önerisinde Name, PartNumber ve Children tutulur. ChildCount ve IsLeaf türetilir. Revizyon, kalıcı referans kimliği ve instance konumu henüz snapshot sözleşmesine dahil edilmedi.

Snapshot üzerinden kararlı özet alınabilir. Özet COM'a dokunmaz ve aynı ağaç için her zaman aynı SHA-256 imzasını üretir.

```csharp
var summary = snapshot.Summarize();

Console.WriteLine(summary.TotalNodeCount);        // kök dâhil
Console.WriteLine(summary.LeafNodeCount);
Console.WriteLine(summary.MaxDepth);              // kök 0
Console.WriteLine(summary.UniquePartNumberCount);
Console.WriteLine(summary.Signature);             // ağacın değişmediğini kanıtlar
```

## B32 hızlı başvuru

Aşağıda yalnızca konuşmada sağlanan IDL’den seçilmiş üyeler var. Tablo tam sözleşme veya tüm üyelerin test edildiği anlamına gelmez. DISPID değerleri hexadecimal yazılmıştır.

| COM tipi | IID | Seçili DISPID değerleri |
|---|---|---|
| Application | 7D2C8116-DC44-0000-0280-030BA6000000 | Documents 60050000, ActiveDocument 60050001, Visible 60050011, Caption 6005001B |
| AnyObject | 7FAFF68C-2E6A-0000-0280-020AEF000000 | Name 60040002, GetItem 60040004 |
| Collection | 91D1D553-495C-11D1-A26E-0000F87546FD | Name 60040003, Count 60040004, _NewEnum FFFFFFFC |
| Document | 7FBD9D5A-CFBA-0000-0280-030BA6000000 | FullName 60050000, SaveAs 60050014, ExportData 60050015 |
| Documents | 7FBD9BE6-3CBE-0000-0280-030BA6000000 | Add 60050000, Item 60050001, Open 60050002, Read 60050003, NewFrom 60050004 |
| ProductDocument | C9090BFC-5B42-11D1-A124-080009DCA4AE | Product 60060000 |
| Product | 180C7AA4-5B43-11D1-A124-080009DCA4AE | Products 60050000, PartNumber 6005000B, Revision 6005000D, Update 6005001E, ReferenceProduct 6005001F |
| Products | 01B73398-5B43-11D1-A124-080009DCA4AE | Remove 60050004, Item 60050005 |

## Kanıt ve sınırlar

| Alan | Bilinen sonuç |
|---|---|
| Connect ve getter’lar | CATIA V5 B32 üzerinde Caption, FullName, Visible ve pencere değerleri okundu. |
| Document | ActiveDocument, Name, FullName, Saved, ReadOnly, katman ve filtre okundu. Bazı belgelerde Path boştu. |
| Collections | İndeks ve isim erişimi, Count, foreach ve LINQ çalıştı. Bir oturumda 249 belge listelendi. 248 CATPart ve 1 CATProduct. |
| Product Tree | Recursive okuma örneğinde 1.043 satırlık kesitte 915 yaprak, 128 ara düğüm, 250 farklı PartNumber vardı. Tam ağacın sayıları bilinmiyor. Satır, belge, instance ve benzersiz referans sayıları ayrı kavramlardır. |
| Ölçülen tam ağaç | 19 Aralık 2026 ölçümünde 1454 düğüm, 1251 yaprak, 203 ara düğüm, en büyük derinlik 5, en geniş dal 77 çocuk, 338 farklı parça numarası. 20 turun tamamı aynı SHA-256 imzasını verdi. |
| Dispose | Konsolda 249 belge görüldü. Dispose sonrası eski Document.Name erişimi ObjectDisposedException ile reddedildi. Yeniden bağlantı başarılı oldu. Bu test bellek sızıntısı olmadığını kanıtlamaz. |
| Ölçüm aracı | `--benchmark` modu CATIA B32 üzerinde çalıştı. 1 ısınma ve senaryo başına 10 ölçüm. Senaryo A ve B aynı ağacı üretti, karşılaştırma geçerli. |
| Ölçülen bellek | `GetTree` başına 2,32 MB (A) ve 2,59 MB (B) ayrılan yönetilen bellek. Yönetilen yığın ve istemci özel baytları tur tur artmak yerine salındı. Tek başına sızıntı kanıtı değildir. |
| Oturum sonrası CATIA | Ölçüm sonrasında CNEXT.exe çalışmaya devam etti, PID değişmedi. Belgeye yazma veya kapatma çağrısı yapılmadı. |
| Birim testleri | `tests/CadBridge.Catia.UnitTests` içinde `ProductTreeSummaryTests` ile 7 gerçek test var. Toplam 8 test geçti. Entegrasyon test projesi hâlâ boş şablon. |
| Açık doğrulamalar | Start, yanlış thread, eşzamanlı iki session, CATIA’nın dışarıdan kapanması, setter’lar, Open/Add/SaveAs/ExportData, montaj değişiklikleri ve diğer CATIA sürümleri. |
| Açık doğrulamalar (ölçüm) | `GetTree` süresinin kaynağı, `ComSession.Track` ve `WeakReference` birikiminin etkisi, CATIA process belleğinin ölçülmesi, ölçümün aktif olmayan veya CATProduct olmayan belge ile denenmesi, sürüm karşılaştırması için git deposu. |

## Daha önce çözülen sorunlar

- NU5019 için paket README yolunu kontrol et. Şablon Class1.cs yerine gerçek tipleri kullan.
- CS0102 için Item metodu ile indexer metadata adlarını ayır.
- CS1729 ve CS7036 için constructor zincirini birlikte değiştir. ProductDocument üç parametre alır (session, document, productDocument). Çoğu wrapper iki parametre alır (session, com).
- CS1674 için CatiaApplication IDisposable uygular. CS0121 için CatiaApplication sınıfının yanlışlıkla CatiaCollection.cs içinde de tanımlanmadığını kontrol et.
- Eski _com alanıyla yeni ComReference<T> desenini karıştırma. Her yeni wrapper aynı session’ı taşımalı.

Yeni ölçüm eklerken tarih, commit, ortam, komut, sonuç ve test kapsamını birlikte kaydet. Ham CAD ağacını belgeye yapıştırma.
