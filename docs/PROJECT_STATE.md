# CadBridge.Catia | Proje durumu

19 Aralık 2026 tarihli konuşma devri. Kaynak depo bu belge hazırlanırken incelendi. Durum, depodaki koddan, konsol çıktısından ve `artifacts/benchmarks/` altındaki rapor dosyalarından derlendi.

## En son nerede kaldık?

Yol haritasının 1. adımı iki ölçüm turunda tamamlandı. İlk tur 19 Aralık 2026 01:19, ikinci tur 01:46 (yerel) tarihinde çalışan CATIA V5 B32 oturumunda alındı. İkinci tur ayrıca COM çağrı profilini, oturum referans sayaçlarını ve CATIA process belleğini kapsadı.

Ölçülen ağaç her iki turda aynıdır: 1454 düğüm, 1251 yaprak, 203 ara düğüm, en büyük derinlik 5, en geniş dal 77 çocuk, 338 farklı parça numarası. Ağaç imzası `172F71CA…C25D3` ve tüm turlarda aynıdır, karşılaştırma geçerli.

En önemli bulgu: `GetTree` süresinin **%99,97'si COM çağrılarının içindedir**, yönetilen ağaç kurulumu 4,4 ms'de kalır. En pahalı tek çağrı `Products` (çocuk koleksiyonunu alma) ve tek başına toplam sürenin %46'sını alır. Ölçülen 8722 COM çağrısının tamamı CATIA tarafında işlenir.

Bellek tarafında her `GetTree` tam olarak **8722 referans** izlemeye alır. Senaryo A'da oturumun referans listesi tur başına 8722 ile büyür, 61060'a kadar çıkar ve sıkıştırma ile temizlenir. Senaryo B'de her tur yeni oturum açıldığı için birikim olmuyor, sayaç sabit 8728'de kalır.

Sıradaki iş, 4. adımın kalanı: ShapeFactory'nin yazma yolları ve NuGet
yayını. Üç boyutlu görüntüleme, kamera zinciri ve topoloji modülü yazıldı
ve canlı CATIA B32'de doğrulandı.

## Depo geçmişi temizliği

19 Aralık 2026'da ilk günlerin notlarında bir müşteri dosyasının adı
kalıntı olarak duruyordu. Ad çalışma ağacından silindi ve `main` dalının
**tamamı** yeniden yazıldı, böylece ad hiçbir commit'te kalmadı.

Yeniden yazma sonrası:

- `main` dalındaki 45 commit'in tamamı yeni hash aldı.
- Dokümanlardaki commit atıfları yeni hash'lere güncellendi.
- `refs/original` yedekleri silindi, reflog süresi doldu, nesneler toplandı.
- `origin/main` force-push ile güncellendi.
- Eski commit artık sunucuda da bulunamıyor: `git fetch origin 9ceb2b3`
  "couldn't find remote ref" döndürüyor.

**Depoya hiçbir müşteri verisi girmiyor.** Denetim sonucu: parça numarası
kalıbı yok, gerçek CAD dosyası adı yok, mutlak dosya yolu yok. Ölçüm
raporları yalnızca sayı, süre ve ağaç imzası taşıyor. `cad/` klasörü
test verisi için ama `.gitignore` içinde ve depoya girmiyor.

## Parça modülü

4. adımın ilk maddesi kapandı. `MecModTypeLib.tlb` içindeki dört arayüzün IID
ve DISPID'leri **kendi tip kitaplığı okuyucumuzla** okundu; hiçbiri tahmin
edilmedi.

| Arayüz | IID | Kullanılan üyeler |
|---|---|---|
| `PartDocument` | 818C8B33-806B-0000-0280-030D3B000000 | `Part` 0x60060000, `Product` 0x60060001 |
| `Part` | D402D912-39A4-11D1-A26C-0000F87546FD | `Bodies` 0x60050004, `MainBody` 0x60050000, `Update` 0x60050017 |
| `Bodies` | EB50B19A-3B2D-11D1-A26C-0000F87546FD | `Count` 0x60040004, `Item` 0x60050001, `Add` 0x60050000 |
| `Body` | F5303B8F-39AD-11D1-A26C-0000F87546FD | `Name` 0x60040002 |

SDK'ya eklenenler: `Document.AsPartDocument()`, `PartDocument.Part`,
`PartDocument.Product`, `Part.Bodies`, `Part.MainBody`, `Part.Update`,
`BodyCollection.Item(int)`, `BodyCollection.Add()` ve `Body`.

### Önemli gözlem: bir parça belgesinin hem Part'i hem Product'i vardır

`PartDocument` arayüzünde `Part` 0x60060000'da, `Product` ise 0x60060001'de
bulunur. `ProductDocument` arayüzünde ise `Product` 0x60050000... hayır,
0x60060000'dadır. Yani iki arayüz aynı DISPID'yi farklı şeye bağlıyor ve
ikisi de `Document`'ten türediği için **kardeş** olmalıdır. `PartDocument`
`ProductDocument`'dan türetilseydi yanlış üyeye erişilirdi.

`Part` arayüzünde `PartNumber` yoktur; parça numarası parça belgesinin
`Product` üzerinden okunur.

### Doğrulama

`CatiaPartModuleTests` içinde 3 test var, 19 Aralık 2026'da canlı CATIA V5
B32 oturumuna karşı 3/3 geçti:

| Test | Sonuç |
|---|---|
| Açık bir CATPart'ta gövde listeleme | Gövde sayısı okundu ve gövdelerin adları listelendi |
| Parça belgesinin Product'i | Ad ve parça numarası okundu |
| Bir montajda `AsPartDocument()` | `InvalidOperationException` ile reddedildi |

`Bodies.Item` için VARIANT indeks kullanımı tahminle değil, gerçek sunucuda
doğrulandı.

### Parça modülünün tamamlanması

`Body.Shapes`, `Part.GeometricElements`, `Part.HybridBodies`, `Part.AxisSystems`
ve `Part.FindObjectByName` eklendi. Yeni sarmalayıcılar: `Shape`,
`ShapeCollection`, `GeometricElement`, `GeometricElementCollection`,
`HybridBody`, `HybridBodyCollection`, `AxisSystem`, `AxisSystemCollection`.

| Arayüz | IID |
|---|---|
| `Shape` | 2F7D87A9-3FF6-11D1-A26C-0000F87546FD |
| `Shapes` | 4865577D-3FF7-11D1-A26C-0000F87546FD |
| `GeometricElement` | 9BABE7DE-6A87-11D1-A280-0000F87546FD |
| `GeometricElements` | 6ECEC8A4-6A86-11D1-A280-0000F87546FD |
| `HybridBody` | 49EC1846-E827-11D2-9265-006094B9A462 |
| `HybridBodies` | E567225A-E83D-11D2-9265-006094B9A462 |
| `AxisSystem` | 6E1073C2-D7CB-11D3-85A0-00108301432B |
| `AxisSystems` | DBC3C6D0-D7CB-11D3-85A0-00108301432B |

Canlı CATIA B32'ye karşı ölçülen sonuç (açık bir CATPart):

| Gösterge | Değer |
|---|---|
| Gövde | 1 |
| Gövdenin şekli | 1 |
| Eksen sistemi | 1 ("Absolute Axis System", current True) |
| Hybrid gövde | 1 |
| Geometrik eleman | 0 |

`AxisSystem.IsCurrent` için VARIANT_BOOL marshalling'i gerçek sunucuda
doğrulandı. `FindObjectByName` bir gövde adını buldu.

### Bilgi modülü: parametreler, ilişkiler ve seçim

`Part.Parameters`, `Part.Relations`, `HybridBody.HybridShapes` ve
`Document.Selection` eklendi.

Arayüzler üç ayrı tip kitaplığında dağılıyor:

| Arayüz | Tip kitaplığı | IID |
|---|---|---|
| `Parameters` | KweTypeLib.tlb | 60CE5A40-5478-11D1-A272-0000F87546FD |
| `Parameter` | KweTypeLib.tlb | 633D122D-51C9-11D1-A271-0000F87546FD |
| `ParameterSet` | KweTypeLib.tlb | BB818311-B192-46BE-ABCD-B55ED69DD092 |
| `Relations` | KweTypeLib.tlb | BFB06FF8-5478-11D1-A272-0000F87546FD |
| `Relation` | KweTypeLib.tlb | 0DBE5A92-5466-11D1-A272-0000F87546FD |
| `Selection` | InfTypeLib.tlb | 816AAD14-C5E5-0000-0280-030D3B000000 |
| `SelectedElement` | InfTypeLib.tlb | 6EF9EAD4-7378-11D4-85B4-00508B675233 |
| `HybridShapes` | MecModTypeLib.tlb | 89734E01-834A-0000-0280-020C70000000 |
| `HybridShape` | MecModTypeLib.tlb | 8964042E-D4FD-0000-0280-020E60000000 |

Canlı CATIA B32'ye karşı ölçülen sonuç (açık bir CATPart):

| Gösterge | Değer |
|---|---|
| Parametre | 18 |
| Parametre değerleri | "0mm", "1", "true" ve parça numarası olarak okundu |
| Salt okunur parametre | Eksen yönü parametrelerinde doğru olarak True |
| İlişki | 0 (bu parçada ilişki yok, koleksiyon çalışıyor) |
| Seçili eleman | 0 |

`Parameter.ValueAsString` için BSTR dönüş tipi ve `Relation.IsConst` /
`Relation.IsActivated` için VARIANT_BOOL marshalling'i gerçek sunucuda
doğrulandı.

### FindObjectByName'in dönüş tipi

`Part.FindObjectByName` döndüğü nesnenin somut tipi bilinmez. Bu yüzden
`CatiaObject` ile sarılır ve yalnızca adı okunabilir. Tip önemliyse nesne
tipize edilmiş koleksiyonlarda aranmalıdır. Ham COM nesnesi public API'den
dışarı çıkmaz.

## Yayınlanabilir belge seti

`docs/` altında, kütüphaneyi baştan anlatan ve internette yayımlanabilir bir
belge seti oluşturuldu. İngilizce set kök dizinde, Türkçe karşılıkları
`docs/tr/` altında.

Belge seti artık **GitHub Pages** üzerinden de yayımlanıyor. `docs/` klasörü
Jekyll kaynağı; `.github/workflows/pages.yml` işi siteyi kurup dağıtıyor.
`PROJECT_STATE.md` ve `ROADMAP.md` geliştirme sürecinin iç notlarıdır,
yayınlanan sitenin parçası değildirler.

| Belge | İngilizce | Türkçe |
|---|---|---|
| Hub | `docs/index.md` | `docs/tr/index.md` |
| Genel bakış | `docs/overview.md` | `docs/tr/overview.md` |
| COM katmanı | `docs/com-interop.md` | `docs/tr/com-interop.md` |
| Ürün ağacı ve BOM | `docs/product-tree-and-bom.md` | `docs/tr/product-tree-and-bom.md` |
| Ölçüm ve performans | `docs/measurement-and-performance.md` | `docs/tr/measurement-and-performance.md` |
| Yaşam döngüsü ve hatalar | `docs/lifecycle-and-errors.md` | `docs/tr/lifecycle-and-errors.md` |
| Kullanım rehberi | `docs/usage-guide.md` | `docs/tr/usage-guide.md` |
| Test stratejisi | `docs/testing.md` | `docs/tr/testing.md` |

Bu belgeler geliştirme günlüğü değil, konu odaklı açıklamalardır. İç
notlar olan `PROJECT_STATE.md` ve `ROADMAP.md` ayrı durur.

Yayım öncesi denetim: hiçbir müşteri adı, dosya yolu veya parça adı yok.
Ağaç imzası yayımlanacak metinlerde gerçek değer yerine örnek bir değerle
gösteriliyor. Ölçüm sayıları ve süreler yapısal bilgi olduğu için
korundu.

## 3. adım özeti

3. adımın üç maddesi de kapandı. Belge yaşam döngüsü (Open, Add, Read, NewFrom, SaveAs, Close, STEP export) geçici kopyalarla doğrulandı. Product metadata setter'ları CATIA V5 B32 tip kitaplığından okunan DISPID'lerle eklendi ve deneme montajında doğrulandı. BOM gruplama kuralı belirlendi, kullanım adedi ile benzersiz referans sayısı ayrıldı ve ağaç anlık görüntüsü revizyonu taşımaya başladı.

## Tip kitaplığı okuyucu

Setter DISPID'leri tahmin edilmedi. Örnek programın `--type-lib` modu `PSTypeLib.tlb` ve `InfTypeLib.tlb` dosyalarından arayüz üyelerini DISPID ve invoke türüyle döküyor. OleView'ın scriptable hâli gibi çalışıyor, yalnızca okuyor ve kod üretmiyor.

```powershell
CadBridge.ConsoleSample.exe --type-lib "C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\PSTypeLib.tlb" --interface Product
```

B32'de `Product` arayüzünde put içeren alanlar: PartNumber (0x6005000B), Revision (0x6005000D), Definition (0x6005000F), Nomenclature (0x60050011), DescriptionRef (0x60050015), DescriptionInst (0x60050017). Taban nesnede Name (0x60040002). `Source` (0x60050013) de put içeriyor ama tipi belirlenemediği için eklenmedi.

## Product metadata setter'ları ve BOM

19 Aralık 2026'da canlı CATIA B32'ye karşı `CatiaProductAssemblyTests` ile doğrulandı.

| Yetenek | Sonuç |
|---|---|
| `PartNumber`, `Revision`, `Nomenclature`, `Definition`, `DescriptionRef` yazma | Yazılıyor ve geri okunuyor |
| `DescriptionInst` yazma | Yalnızca bileşende etkili, kök üründe boş kalıyor |
| Instance adı değiştirme | Çalışıyor |
| Bileşen ekleme ve kaldırma | Çalışıyor |

### Gruplama kuralı

`ProductTreeSummary.GroupingRule`: **referans ürünün parça numarası ve revizyonu sırayla karşılaştırılır, kök düğüm satır sayılmaz.** Kullanım adedi ile benzersiz referans sayısı ayrı ayrı raporlanıyor:

| Gösterge | Anlamı |
|---|---|
| `InstanceCount` | Kullanılan toplam instance sayısı, kök hariç |
| `UniqueReferenceCount` | Benzersiz referans sayısı, yani BOM satır sayısı |
| `BomEntries` | Her satırda parça numarası, revizyon, kullanım adedi ve instance adları |

Ağaç anlık görüntüsü artık referans ürünün revizyonunu da taşıyor (`ProductTreeNode.Revision`). Bu, ağaç okumasına düğüm başına bir COM çağrısı ekliyor; maliyet ölçüldü ve aşağıda kayıtlı.

### Revision okumanın maliyeti

19 Aralık 2026'da aynı montaj üzerinde ölçüldü.

| Gösterge | Önce (`699d2f9`) | Sonra (`9e0ad50`) | Değişim |
|---|---|---|---|
| Tur başına COM çağrısı | 8722 | 10176 | +1454 (%16,7) |
| `Revision` çağrısının payı | — | 1454 çağrı, 1200 ms, çağrı başına 0,275 ms | Çağrı süresinin %7,32'si |
| Profil gezinme süresi | 13304 ms | 16387 ms | — |
| Ayrılan bellek medyanı (senaryo A) | 2 172 632 B | 2 351 832 B | +179 200 B (%8,3) |
| İzlenen referans | 4361 | 4361 | değişmedi |
| `GetTree` medyanı (senaryo A) | 17023 ms | 16330 ms | Gürültü sınırında |

Duvar saat süresi farkı güvenilir değil, aynı montajda tur süresi 11 s ile 27 s arasında salınıyor. Güvenilir olan: revizyon okuması ağaç başına **1454 COM çağrısı** ekliyor ve **1,2 saniyelik** COM süresi ekliyor.

Bu yüzden `GetTree(bool includeRevision)` aşırı yüklemesi eklendi. `includeRevision: false` ile revizyon okunmuyor, ağaç okuması %7 hızlanıyor ama BOM artık aynı parça numarasının farklı revizyonlarını ayıramıyor.

### Ölçülen CATIA davranışları

- **Bir belge içinde parça numarası benzersizdir.** `AddNewProduct` numarayı otomatik benzersizleştiriyor ve alınmış bir numarayı yazmak sessizce yok sayılıyor. Bu yüzden aynı belgede aynı parça numarası, farklı revizyonlu iki referans kurulamıyor; bu senaryo birim testiyle kural düzeyinde doğrulanıyor.
- **`DescriptionInst` yalnızca bileşende vardır.** Kök üründe yazma etkisizdir.
- **Testler sıralı çalışmalı.** xunit test sınıflarını paralel koşuyor ve hepsi aynı CATIA oturumunu paylaşıyor. Paralel çalışmada bir sınıfın aktif belgeyi değiştirmesi ya da belge kapatması diğer sınıfın testlerini kırıyordu. Entegrasyon projesine `[assembly: CollectionBehavior(DisableTestParallelization = true)]` eklendi.

## Belge yaşam döngüsü testleri

## Belge yaşam döngüsü testleri

19 Aralık 2026'da canlı CATIA V5 B32 oturumuna karşı 2/2 geçti.

| İşlem | Sonuç |
|---|---|
| `Documents.Add("Product")` | Yeni ürün oluştu |
| `SaveAs` | Dosya oluştu |
| `Documents.Open` | Ad ve tam yol doğru, belge yeniden açılabiliyor |
| `Documents.Read` | Okuma yolu çalışıyor |
| `Documents.NewFrom` | Türetilmiş belge oluştu |
| `SaveAs` (türetilmiş) | İkinci dosya oluştu |
| `ExportData` | **"stp" formatı kabul edildi**, 2066 baytlık STEP dosyası üretildi |
| `Close` | Belgeler kapandı |
| Belge sayısı | 249'dan 249'a döndü, hiçbir belge kalmadı |

### Önemli bulgu: STEP format dizesi

**CATIA V5 B32 `ExportData` için `"stp"` formatını kabul ediyor, `"STEP"` formatını reddediyor.** Reddedilen çağrı CATIA'dan "The method ExportData failed" olarak geliyor. Format dizesi dosya uzantısından bağımsız, uzantı `.step` olsa bile "stp" kullanılmalı.

İlk denemede hatanın "boş üründe geometri yok"tan kaynaklandığı varsayılmıştı. Yanlıştı: test kendi oluşturduğu geometrisiz ürünü sorunsuz aktarabildi. Tek sebep format dizesiydi. Bu davranış `Document.ExportData` XML açıklamasına yazıldı.

### Test izolasyonu

Bütün dosyalar tek bir geçici dizinde (`%TEMP%\CadBridgeLifecycle-<guid>`) oluşturulur ve test sonunda silinir. Mevcut hiçbir dosyaya yazılmaz. Test ortasında başarısız olsa bile belgeler `finally` bloğunda kapatılır; ayrıca test başlarken önceki başarısız koşumların bıraktığı belgeler kapatılır. Kaynak dosya `CADBRIDGE_STEP_SOURCE` ortam değişkeniyle verilebilir.

### Ortam notu

Açık 250 belgenin tamamı diskte var olmayan tek bir klasörü gösteriyor. CATIA oturumu 18 Aralık'ta açıldığından beri hiç kapatılmamış ve gösterilen yol bayat. Bu yüzden dışa aktarım kaynağı oturumdaki belgelerden seçilemiyor.

## Dispatcher kararı

19 Aralık 2026'da değerlendirildi, **A seçeneği** benimsendi: mevcut senkron sözleşme korunuyor, SDK dispatcher sağlamıyor.

Gerekçe: ölçüm, async'nin asıl kazancının çağrıyı beklemekten çok thread'i bloklamamak olduğunu gösteriyor. Connect medyanı 0,52 ms, ağaç okuması 12–20 s. Dispatcher bu maliyeti ortadan kaldırmıyor, yalnızca taşıma katmanı ekliyor. B ve C'nin getireceği iptal ve kapanış kuralları da COM çağrısı bitene kadar beklenemediği için yarı çalışır durumda kalıyor.

Bu karar bir yan fayda da getiriyor: SDK async API sağlamadığı için public async çağrıdan canlı COM wrapper dönme riski ortaya çıkmıyor.

Tüketiciler için önerilen desen README'ye eklendi: işi kendi STA thread'inde çalıştırıp yönetilen snapshot'ı thread dışında okumak.

Yeniden değerlendirme koşulu: bir tüketicinin web servis veya worker servisi bağlamında SDK'yı kullanması gerekirse ve kendi STA thread'ini kurmak istemiyorsa, o zaman tek seferlik async çalıştırıcı (B) veya yaşayan oturumlu dispatcher (C) uygulanmalıdır.

## ComSession.Track optimizasyonu

`699d2f9` commit'i. Ölçüm gösterdi ki her wrapper aynı COM nesnesini iki kez izliyordu: taban sınıf genel `AnyObject` görünümü olarak, türetilmiş sınıf kendi arayüzü olarak. İzlenen her referans bir `ComReference`, bir `WeakReference` ve bir GC handle maliyetinde.

Değişiklik: referans COM nesnesini bir kez tutuyor, türetilmiş sınıflar kendi arayüzlerine izlenen değerin cast'iyle ulaşıyor. Cast çalışma zamanının arayüz önbelleğinden geçiyor, ayrı bir izlenen referans gerekmiyor.

| Gösterge | Önce (`977a3de`) | Sonra (`699d2f9`) | Değişim |
|---|---|---|---|
| Tur başına izlenen referans | 8722 | 4361 | **%50 azalma** |
| Tur sonunda izlenen referans (senaryo A) | 52338 | 26169 | %50 azalma |
| GC handle sayısı | 8722/tur | 4361/tur | %50 azalma |
| Ayrılan bellek, medyan (senaryo A) | 2 362 056 B | 2 172 632 B | −189 424 B (%8,0) |
| Ayrılan bellek, medyan (senaryo B) | 2 586 968 B | 2 270 136 B | −316 832 B (%12,2) |
| COM çağrı sayısı | 8722 | 8722 | değişmedi |
| Ağaç imzası | 172F71CA…C25D3 | 172F71CA…C25D3 | **birebir aynı** |
| Düğüm, yaprak, derinlik | 1454 / 1251 / 5 | 1454 / 1251 / 5 | aynı |

Duvar saat süresi senaryo A'da 20610 ms'den 17023 ms'ye, senaryo B'de 23269 ms'den 20739 ms'ye indi, ancak bu **optimizasyona bağlanamaz**. Aynı montajda tur süresi 11,5 s ile 30,2 s arasında salınıyor, yani gözlenen fark gürültü sınırında. Sürenin %99,97'si CATIA'nın IDispatch işlemlerinde olduğu için yönetilen taraftaki kazancın duvar saatine yansıması beklenmiyor.

Doğrulama: 27 birim testi ve canlı CATIA B32'ye karşı 7 entegrasyon testi geçti. Ağaç sırası, instance tekrarları ve COM çağrı sırası değişmedi.

Depo 19 Aralık 2026'da `https://github.com/uzansadik/CadBridge` adresine public olarak push edildi. MIT lisansı, `Copyright (c) 2026 Sadık Uzan`. Dal `main`. Artık sürüm karşılaştırması commit kimliği üzerinden yapılabilir.

## Test altyapısı bulgusu

`tests/CadBridge.Catia.IntegrationTests` projesi daha önce hiçbir zaman gerçekten test çalıştırmıyordu. `dotnet test` sessizce yalnızca derleme yapıp çıkıyordu. Nedeni, projeye ait `obj/CadBridge.Catia.IntegrationTests.csproj.nuget.g.props` dosyasında NuGet paket kökü değişkeninin `NuGetPackageRoot` yerine `_NuGetPackageRoot` olarak yazılmış olmasıydı. Bu yüzden `Microsoft.NET.Test.Sdk.props` dosyasının koşullu import'u çözülemiyor, `IsTestProject` boş kalıyor, `OutputType` `Library` olarak çözülüyor ve test platformu çıktıya hiç kopyalanmıyordu.

`dotnet restore --force` ile düzeldi. Proje dosyasında hata yoktu, sorun yalnızca bayat `obj/` durumundaydı.

Sonuç: projede "boş şablon" görünen entegrasyon testleri aslında hiç çalışmıyordu. Şimdi gerçek testler var ve çalışıyor. `obj/` dizini `.gitignore` ile dışarıda bırakıldığı için bu durum depoya taşınmaz, ancak yeni bir makinede ilk kurulumda `dotnet restore` çalıştırılmalıdır.

## Konum, görüntüleme ve ekran görüntüsü modülü

19 Aralık 2026'da canlı CATIA V5 B32 oturumuna karşı doğrulandı.

| Arayüz | IID | Kitaplık |
|---|---|---|
| `Position` | 50884DF4-9405-11D1-A5E2-00A0C95AF74C | InfTypeLib |
| `Move` | 8DB9CA92-9403-11D1-A5E2-00A0C95AF74C | InfTypeLib |
| `Viewer` | 80BA5F08-1DAB-0000-0280-030BA6000000 | InfTypeLib |
| `Viewer3D` | 7F8C8382-D814-0000-0280-030BA6000000 | InfTypeLib |
| `Viewers` | 80BA53E7-7FCB-0000-0280-030BA6000000 | InfTypeLib |
| `Window` | 7FBD9AB0-6840-0000-0280-030BA6000000 | InfTypeLib |
| `Windows` | 7FBD96B9-3FA0-0000-0280-030BA6000000 | InfTypeLib |
| `Reference` | 81799037-B0F2-0000-0280-030D3B000000 | InfTypeLib |

### Ölçülen sonuçlar

| Gösterge | Değer |
|---|---|
| Dönüşüm matrisi | 12 değer: 1,0,0, 0,1,0, 0,0,1, 0,0,0 (birim matrisi) |
| Move | Mevcut |
| Pencereler | 2, her birinde 1 viewer |
| Ekran görüntüsü | BMP olarak 3 040 650 bayt |
| `CatCaptureFormat` | CGM, EMF, TIFF, gri TIFF, BMP, JPEG, PDF, SVG |

Dönüşüm matrisinin 12 değer olması tahminle değil, gerçek sunucuda okunarak doğrulandı.

### Enum değerleri de okuyucudan geliyor

`CatCaptureFormat` gibi enum'ların değerleri `ITypeInfo` üzerinden okunabiliyor. Tip kitaplığı okuyucusuna enum desteği eklendi: değer, `VARIANT` birliğinin içinden alınıyor. Böylece hiçbir enum değeri tahmin edilmiyor.

### Yazma yolları testte çağrılmadı

`Position.SetComponents` ve `Move.Apply` montajı taşıyacağı için canlı oturumda çağrılmadı. `Viewer.CaptureToFile` yalnızca geçici bir klasöre yazdı ve dosya test sonunda silindi.

## Tip kitaplığı IDL dökümleri ve üç boyutlu görüntüleme

19 Aralık 2026'da `oleview/IDL/` altına üç tip kitaplığının **tam** IDL
dökümü konuldu: `InfTypeLib.IDL`, `MecModTypeLib.IDL` ve `PartTypeLib.IDL`.
Bunlar UTF-16LE kodlanmış; UTF-8'e çevrilerek okundu. Dökümler
`oleview/` altında ve depoya girmiyor, ama sözleşmelerin tamamı artık
tahmin edilmeden yazılabiliyor.

### Üç boyutlu görüntüleme ve kamera zinciri

`Viewer3D` ve kamera/bakış noktası zinciri eklendi.

| Arayüz | IID | Kitaplık |
|---|---|---|
| `Viewer3D` | 7F8C8382-D814-0000-0280-030BA6000000 | InfTypeLib |
| `Viewer2D` | 80BA7F3C-060B-0000-0280-030BA6000000 | InfTypeLib |
| `Viewpoint3D` | 809B55CA-39CC-0000-0280-030BA6000000 | InfTypeLib |
| `Viewpoint2D` | 80BA69B0-6CA4-0000-0280-030BA6000000 | InfTypeLib |
| `Camera` | 80BA687F-12CE-0000-0280-030BA6000000 | InfTypeLib |
| `Cameras` | 80BA682E-7C1B-0000-0280-030BA6000000 | InfTypeLib |
| `LightSource` | 80BA67B5-BBAB-0000-0280-030BA6000000 | InfTypeLib |
| `LightSources` | 80BA6760-FB5E-0000-0280-030BA6000000 | InfTypeLib |

SDK'ya eklenenler: `Viewer.AsViewer3D()`, `Viewer.AsViewer2D()`,
`Viewer.NewCamera()`, `Document.Cameras`, `Viewer3D` (Viewpoint3D, Translate,
Rotate, LightSources, LightingIntensity, LightingMode, NavigationStyle,
RenderingMode, NearLimit, FarLimit, ClippingMode, Foggy, Ground),
`Viewer2D`, `Viewpoint3D` (GetOrigin, PutOrigin, FocusDistance,
GetSightDirection, PutSightDirection, GetUpDirection, PutUpDirection,
ProjectionMode, Zoom, FieldOfView), `Viewpoint2D`, `Camera`, `CameraCollection`,
`LightSource` ve `LightSourceCollection`.

Altı enum eklendi ve değerleri IDL'den okundu: `CameraType`,
`ProjectionMode`, `LightingMode`, `NavigationStyle`, `RenderingMode` (23
değer) ve `ClippingMode`.

`Viewer` sealed olmaktan çıkarıldı; `Viewer3D` ve `Viewer2D` ondan türedi.
Mevcut imzalar değişmedi.

### Düzelme: `PartServices` bir `odl` değil, `dual` arayüz

Dökümde `PartServices` şöyle tanımlı:

```
interface PartServices : AnyObject {
    HRESULT GetSubElements([in] AnyObject* iObject, [in] long iSubElementDimension,
                           [in] VARIANT_BOOL iDuplicates, [out, retval] References** oSubElements);
    HRESULT GetNearSubElements(...);
};
```

Önceki sürümde bu arayüz `InterfaceIsIUnknown` olarak bildirilmişti ve
vtable sırası IDispatch'in dört yuvası atlandığı için kaymıştı. Bu, canlı
sunucudaki `RPC_E_SERVERFAULT` hatasının en olası nedeni. Bildirim
`InterfaceIsIDispatch` olarak düzeltildi ve nesne parametreleri
`VT_DISPATCH` olarak taşınıyor.

### Topoloji: `GetBoundary` yolu bulundu

Döküm, `Boundary : Reference` olduğunu gösteriyor. Yani topoloji
nesneleri (`Face`, `Edge`, `Vertex`) bilgi kitaplığındaki `Reference`
arayüzünden türeyen sınıflar.

| Arayüz | IID |
|---|---|
| `Boundary` | 58B6ADE0-1BAE-11D6-8060-0010B5D44AB2 |
| `Face` | 0DD02330-1BE1-11D6-8060-0010B5D44AB2 |
| `PlanarFace` | 1B7551D0-1BE1-11D6-8060-0010B5D44AB2 |
| `CylindricalFace` | 29A45170-31F0-11D6-8066-0010B5D44AB2 |
| `Edge` | 24E09FB0-1BE1-11D6-8060-0010B5D44AB2 |
| `RectilinearTriDimFeatEdge` | 339F6470-31F1-11D6-8066-0010B5D44AB2 |
| `Vertex` | 48CB0EE0-1BE1-11D6-8060-0010B5D44AB2 |

`Shapes.GetBoundary(BSTR)` (0x60050001) ve `Sketches.GetBoundary(BSTR)`
(0x60050002) üyeleri bir sınırı **etiketiyle** döndürüyor: `Face1`,
`Edge2`, `Vertex3`. Bu, `PartServices` olmadan topolojiye giden yol.

SDK'ya eklenenler: `ShapeCollection.GetBoundary(label)`,
`SketchCollection.GetBoundary(label)`, `Boundary`, `Face`, `PlanarFace`,
`CylindricalFace`, `Edge`, `RectilinearEdge` ve `Vertex`.

`Boundary.AsFace()`, `AsEdge()` ve `AsVertex()` arayüz sorgusuyla ayırır.
CATIA'nın gevşek QI davranışı burada da geçerli olabilir, bu yüzden canlı
doğrulama yapılmadan kesin sonuç sayılmaz.

## Analiz ve ölçüm modülü

`Product.Analyze` (PSTypeLib) ve `Part.ShapeFactory` (MecMod) eklendi.

| Arayüz | IID | Kitaplık |
|---|---|---|
| `Analyze` | 1AAB6ED4-BA82-11D1-A5E7-00A0C95AF74C | PSTypeLib |
| `ShapeFactory` | 81463C0E-BBCA-0000-0280-030BA6000000 | PartTypeLib |

### Canlı CATIA B32'de ölçülen değerler

| Ölçüm | Değer |
|---|---|
| Kütle | 769,78 |
| Hacim | 769 782 692 |
| Islak alan | 120 272 183 |
| Ağırlık merkezi | 3 değer: 3587,60 / 0,90 / 2199,34 |
| Atalet matrisi | **9 değer** (3×3) |

Atalet dizisi dokuz değerlik. Üç değer denendiğinde CATIA "The method GetInertia failed" ile reddediyor; boyut SAFEARRAY için belirleyici. Bu, "SAFEARRAY sınırı" maddesinin ikinci örneği: ilki `GetOrigin` ve `GetVectors`, bu da `GetInertia`.

Ölçüler ürünün birim sistemini kullanıyor. Kütüphanede ayrı bir birim dönüşümü yok.

### ShapeFactory kapsamı bilinçli olarak dar

CATIA'nın shape factory'si **88 üye** taşıyor ve her biri kendi tipini döndürüyor (Pad, Pocket, Hole, Revolution, Loft, Fillet, Shell...). Tamamını sarmalamak 88 ayrı sözleşme demek. Bu yüzden dört oluşturma yolu eklendi — sketch'ten ve referanstan Pad ile Pocket — ve sonuç `PartDesignFeature` olarak döndürülüyor, çünkü her özellik tipinin kendi sözleşmesi gerekir.

`ShapeFactory` **MecMod'un `Part` arayüzünde** (0x60050006), PSTypeLib'in `Product` arayüzünde değil. Bu ayrım ilk denemede `DISP_E_MEMBERNOTFOUND` verdi ve düzeltildi.

## PartServices ve topoloji gezinmesi — çözüldü

**Servis nesnesi elde edildi.** CATIA'nın kendi yardım dosyası cevabı veriyor.
`V5Automation.chm` içindeki `PartServices` sayfası şunu söylüyor:

> Set partServices = myPart.GetItem("CATPartServices")

Yani servis nesnesi `Part` üzerinden, jenerik ad erişimcisiyle ve
**`CATPartServices`** adıyla alınıyor — `"PartServices"` adı değil.

SDK'da `Part.PartServices` bu yolu deniyor: önce `GetItem("CATPartServices")`,
sonra gövde koleksiyonu üzerinden aynı ad, en son olarak gövde koleksiyonunun
kendisi (yedek yol).

### Boyut sırası

Yardım dosyası boyutları ters veriyordu varsayımı çürüttü:

| Değer | Anlam |
|---|---|
| 0 | köşe (vertex) |
| 1 | kenar (edge) |
| 2 | yüz (face) |

SDK'ya `SubElementDimension` enum'u eklendi.

### `GetBoundary` etiketi "Face1" değil

`Shapes.GetBoundary(iLabel)` için yardım dosyası şunu söylüyor:
*"iLabel: Identification of the Boundary object. See Reference.DisplayName."*

Yani etiket, sınırın **GenericNaming** etiketidir. `CreateReferenceFromBRepName`
sayfasındaki açıklama biçimi veriyor: *"the edge surrounded by the face extruded
from line.12 of sketch.4 and the face..."*. Bu yüzden `"Face1"`, `"Edge1"`,
`"PartBody.Face1"` gibi basit etiketler **reddediliyor** (E_FAIL, 0x80004005).

Doğru sıra: `GetSubElements` → `Reference.DisplayName` → `GetBoundary`.

### Canlı CATIA B32'de ölçülen sonuç

20 Aralık 2026'da, hazırlanan üç parça üzerinde ölçüldü.

| İşlem | Sonuç |
|---|---|
| `GetItem("CATPartServices")` | Servis nesnesi elde edildi |
| `GetItem` bilinmeyen ad | `NotImplementedException` — "The method GetItem failed" |
| `CreateReferenceFromGeometry(shape)` | Çalışıyor, `DisplayName` = şeklin adı |
| `GetSubElements(şekil, boyut)` | Çalışıyor, gövdeyle aynı sayılar |
| `Collection.GetItem("1")` | `NotImplementedException` — üye uygulanmamış |

`Box.CATPart` üzerinde, kutu geometrisiyle birebir:

| Boyut | `duplicates: false` | `duplicates: true` |
|---|---|---|
| Vertex | **8** | 8 |
| Edge | **12** | 12 |
| Face | **6** | 6 |

`Cylinder.CATPart` üzerinde:

| Boyut | `duplicates: false` | `duplicates: true` |
|---|---|---|
| Vertex | 0 | 0 |
| Edge | 2 | **4** |
| Face | 3 | **4** |

**`duplicates` sayıyı değiştiriyor.** Yardım dosyası bunu "aynı etiketi ve
seçen özelliği paylaşan öğeler" diye açıklıyor; yani `true` iken bir
kenarın iki komşu yüz tarafından iki kez sayılabiliyor.

`SketchPlane.CATPart` (Geometrical Set) üzerinde `GetSubElements`
`ArgumentException` ile reddediliyor: "The method GetSubElements failed".
Servis katı bir gövde istiyor.

### Referansın iki adı

| | Değer |
|---|---|
| `Reference.DisplayName` | "Face of Pad.1" |
| `Reference.Name` | "Face" |

`Name`, `AnyObject` üzerinden gelen kısa addır; `DisplayName` ise özelliği
belirten genel adlandırma etiketidir.

### İki marshalling kısıtı

**Dönüş tipi arayüz olamaz.** `GetSubElements` dönerken `References`
arayüzü yazıldığında çağrı **sunucuya ulaşmadan** `DISP_E_PARAMNOTFOUND`
(0x80020005) ile düşüyor. .NET'in COM bağlayıcısı dönen nesneyi istediğiniz
arayüze çeviremez; yalnızca nesnenin zaten uyguladığı arayüzlere çevirebilir.
Bu yüzden dönüş tipi `object` oldu ve sarmalayıcı sonucu kendisi çeviriyor.

**Argüman tipi `object` ya da arayüz olabilir.** `OleAutBinder.ChangeType`
çağrısı, argümanın zaten arayüzü uyguladığı durumda hiç dokunmuyor.

### CATIA'nın eksik QI davranışı

`GetSubElements` dönen koleksiyon, `References` arayüzünü (2636C5B8)
**uygulamıyor** — `E_NOINTERFACE` (0x80004002) veriyor. Sadece taban
`Collection` arayüzünü (91D1D553) uyguluyor.

Bu yüzden `Item` üyesi erken bağlı bir arayüzle çağrılamıyor. SDK'da
`Interop/LateBound.cs` yardımcısı üyeyi **adıyla** çağırıyor; CATIA
tarafında çağrı yine DISPID üzerinden gidiyor, sadece üyenin adıyla
bulunuyor. Public API strongly typed kaldı; sadece bu tek yer adla
çağırıyor. `Collection.GetItem` ise bu nesnede hiç uygulanmamış.

### Sınırın geometrisi okunamıyor

`GetSubElements` yüzleri, kenarları ve köşeleri **sayıyor ve adlandırıyor**,
ama döndürdüğü referanslar **topoloji nesnesi değil**. Ölçülen QI sonuçları:

| Arayüz | Sonuç |
|---|---|
| `Boundary` (58B6ADE0) | False |
| `Face` (0DD02330) | False |
| `PlanarFace` (1B7551D0) | False |
| `CylindricalFace` (29A45170) | False |
| `Edge` (24E09FB0) | False |
| `Vertex` (48CB0EE0) | False |

Hiçbiri desteklenmiyor. Yani `PlanarFace.GetOrigin` gibi üyeler bu
referanslar üzerinden **erişilemez**.

`GetBoundary` yolu da ölçülen bütün etiketlerde başarısız (E_FAIL,
0x80004005): `"Face1"`, `"Edge1"`, `"Vertex1"`, `"Face"`, `"Face.1"`,
`"Edge.1"`, `"Vertex.1"`, `"Pad.1"`, `"Face of Pad.1"`,
`"the face of Pad.1"`, `"face of pad.1"`, `"Face1 of Pad.1"`, sketch'in
eleman adları ("Line.1", "Point.1", "Circle.1"), sketch'in adı ("Sketch.1")
ve **normalize edilmiş BRep adının kendisi**.
`CreateReferenceFromName` de GenericNaming etiketini kabul etmiyor
(E_FAIL).

### BRep adıyla referans almak çalışıyor

CATIA'nın kendi makrolarındaki ad biçimi bulundu ve
`Part.CreateReferenceFromBRepName` **çalışıyor**:

| Öğe | Biçim |
|---|---|
| Kenar | `REdge:(Edge:(Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;1)));None:());Face:(Brp:(Pad.1;0:(Brp:(Sketch.1;2)));None:());None:(Limits1:();Limits2:()));WithTemporaryBody;WithoutBuildError;WithSelectingFeatureSupport)` |
| Yüz | `FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:());WithTemporaryBody;WithoutBuildError;WithInitialFeatureSupport;MonoFond;MFBRepVersion_CXR3_SP2)` |

Kaynaklar CATIA'nın kendi yardım dosyasındaki makrolar:
`V5Automation.chm` → `online/CAAScdPriUseCases/macros/CAAPriCreateEdgeFillet.CATScript`
(kenar) ve `CAAPriChangeHole.catvba` (yüz).

**CATIA adı normalize ediyor.** Girdiğimiz kenarda `None:()` vardı, dönen
adda `None:();Cf8:()` oldu ve sona `;MFBRepVersion_CXR3_SP2` eklendi. Yüz
adında da aynı: `None:()` → `None:();Cf9:()`, sürüm sonuna eklendi.
Dönen referansın `Name` değeri CATIA'nın otomatik adı: "CATIAReference16".

**Sonuç:** sınırın **sayımı** ve **adı** okunabiliyor, sınırı **BRep adıyla
referans almak** mümkün, sınırın **geometrisi** okunamıyor.
`Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`,
`RectilinearEdge` ve `Vertex` sarmalayıcıları hazır; çalışan bir
`GetBoundary` etiketi bulunduğunda devreye girecekler.

**Bu, ShapeFactory'nin yazma yollarını da açar:** fillet, pocket ve
benzeri özellikler bir `Reference` bekliyor ve bu referans artık
`CreateReferenceFromBRepName` ile üretilebiliyor.

### Üç boyutlu görüntüleme canlı doğrulaması

20 Aralık 2026'da, hazırlanan `Assembly.CATProduct` üzerinde
`--demo-viewing` ile ölçüldü. Her üye doğru çalıştı.

| Gösterge | Değer |
|---|---|
| Kamera sayısı | 7, hepsi üç boyutlu (iso, front, back, left, right, top, bottom) |
| Görüntüleyici | 1869 x 964 |
| Near / far limit | 118,569 / 225,876 |
| Aydınlatma yoğunluğu | 0,33 |
| Aydınlatma modu | InfiniteLightSource |
| Görüntüleme modu | ShadingWithEdges |
| Gezinme stili | Examine |
| Kırpma modu | Clear |
| Işık kaynağı | 1 |
| Bakış noktası kökeni | 145,17 / 58,21 / 97,82 |
| Bakış yönü | −0,823 / −0,368 / −0,433 |
| Yukarı yön | −0,394 / −0,178 / 0,901 |
| Odak uzaklığı | 172,22 |
| Görüş açısı | 13,5° |
| İzleme | Cylindrical |

### CATIA'nın hata tipleri karışık

CATIA aynı hatayı üç farklı .NET tipiyle bildiriyor: `COMException` (HRESULT
korunur), `NotImplementedException` ("The method X failed") ve `ArgumentException`
("The method X failed"). Bu yüzden SDK'nın COM çağrılarını sarmalayan her yeri
`COMException`'a indirgemek doğru değildir; çağrı yolu hatanın tipini
korumalıdır.

### Öğrenilenler

**CATIA'nın QI davranışı tuzak.** Sunucu, bir nesneye sorulan çok sayıdaki CATIA
arayüz IID'sine yanıt veriyor. Bu yüzden `nesne is IXxx` tip denetimi tek başına
"nesne bu arayüzü uygular" anlamına gelmiyor; `Part.Bodies`, `Part.AxisSystems`,
`Part.GeometricElements` gibi koleksiyonların hepsi `IComPartServices`'e
dönüşüyor, oysa hiçbiri servis nesnesi değil.

**`PartServices` bir `odl, dual` arayüzü.** İlk sürümde
`InterfaceIsIUnknown` ile bildirilmişti; bu, IDispatch'in dört yuvasını atlayıp
vtable sırasını kaydırıyordu. `InterfaceIsIDispatch` ile düzeltildi.

**odl arayüzlerde `bool` dört bayt olur.** IDispatch'te `VARIANT_BOOL` iki bayttır
ve `MarshalAs(UnmanagedType.VariantBool)` şarttır. Bu olmadan yığın kayar ve sunucu
`RPC_E_SERVERFAULT` verir. Bu, `SAFEARRAY` bulgularıyla aynı sınıftan bir
marshalling hatasıdır.

### Araç: CATIA'nın yardım dosyası çevrimdışı okunabiliyor

CATIA kurulumundaki `V5Automation.chm` (18 MB) `hh.exe -decompile` ile bir
klasöre açılabiliyor. İçinde arayüz arayüz sayfaları var; her sayfa üyeleri,
parametre yönlerini ve **çalışma zamanı örneklerini** veriyor. `PartServices`
sayfası bu sayede okundu.

```
C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\V5Automation.chm
```

Döküm geçici bir klasöre açılmalı, depoya girmemeli.

### Araçlar

Tip kitaplığı okuyucu `--member` filtresiyle bir üyeye sahip arayüzleri arar.
IDispatch probu ise canlı nesnelerde ad çözümlemesi yapar. Yardım dosyasının
çevrimdışı dökümü üçüncü ve en güçlü araçtır.

## NuGet paketi

5. adımda paket kimliği, içerik ve tüketici doğrulaması yapıldı.

### Paket içeriği

| Öğe | Durum |
|---|---|
| `lib/net10.0-windows7.0/CadBridge.Catia.dll` | Var |
| `lib/net10.0-windows7.0/CadBridge.Catia.xml` | Var, XML dokümantasyonu pakette |
| `README.md` | Var, galeri sayfasında gösterilir |
| Bağımlılık | Yok, hedef çerçeve `net10.0-windows` |
| Simge | Yok, galeri varsayılan simgeyi gösterir |
| Sürüm | `0.1.0-alpha.1` |
| Lisans | MIT ifadesi (`license type="expression"`) |
| Proje ve depo adresi | `https://github.com/uzansadik/CadBridge` |

### Tüketici doğrulaması

Temiz bir tüketici projesi, yerel feed üzerinden paketi kurup derlendi ve
koşuldu. Yönetilen taraf doğrulandı: ağaç özeti ve BOM gruplaması paketten
gelen tiplerle çalışıyor, gruplama kuralı `P1` için üç instance'ı tek
satırda birleştirdi.

Tekrarlanabilir adımlar:

```powershell
dotnet pack src/CadBridge.Catia -c Release -o artifacts/packages

mkdir tutucu
cd tutucu

# nuget.config: yerel feed artifacts/packages, nuget.org
# Consumer.csproj: PackageReference CadBridge.Catia 0.1.0-alpha.1

dotnet restore
dotnet build -c Release
dotnet run -c Release
```

Beklenen çıktı:

```
Nodes      : 4
Instances  : 3
References : 1
Signature  : 0FF17C7A02B1D7F98EBFF1BE5A9E40840110DC9386A8CF7BD455A77CCCCB3954
  P1 rev A x3 [Part1, Leaf1, Part2]
Grouping rule: Grouped by the part number and the revision of the reference product, compared ordinally. The root node is not a line item.
```

### Üçüncü taraf kapsamı

Kütüphane CATIA'nın COM arayüzlerini **elle yazılmış** sözleşmeler olarak
içerir. Bunlar ürünün genel otomasyon API'sini tarif eden verilerdir; bir C
başlık dosyasının yaptığı işlevi görürler. Paket **Dassault'a ait hiçbir
ikiliyi, tip kitaplığını veya dokümantasyonu içermez**.

Kullanıcının dikkat etmesi gerekenler:

- CATIA V5, Dassault Systèmes'in ürünüdür ve tescilli markadır. Kütüphaneyi
  kullanmak için **geçerli bir CATIA lisansı** gerekir.
- MIT lisansı yalnızca kütüphanenin kendi kodunu kapsar; CATIA'nın lisans
  koşullarını kapsamaz.
- NuGet.org'a yayımlama öncesinde, elle yazılmış arayüz bildirimlerini
  dağıtmanın kullanıcının Dassault lisans sözleşmesiyle uyumlu olduğu
  **kullanıcı tarafından doğrulanmalı**. Bu bir hukuki sorudur ve teknik
  olarak varsayılmamalıdır.

### CI

`.github/workflows/ci.yml` iki iş tanımlar:

- **build**: Windows üzerinde geri yükleme, derleme, birim testleri ve paket.
  Her push ve pull request'te çalışır. Lisanslı CATIA gerektirmez.
- **integration**: canlı CATIA oturumuna karşı entegrasyon testleri.
  Yalnızca elle tetiklenir (`workflow_dispatch`) ve başarısız olsa da
  işi durdurmaz, çünkü koşucuda lisanslı CATIA bulunmaz.

Entegrasyon testleri CI'ın hızlı işinden ayrı tutuldu.

### NuGet yayını: trusted publishing

Paket, uzun ömürlü bir API anahtarı olmadan yayımlanıyor. GitHub
Actions çalıştığında OIDC jetonu üretiyor, nuget.org bu jetonu doğrulayıp
**bir saat geçerli** geçici bir API anahtarı veriyor ve iş bu anahtarla
paketi gönderiyor.

nuget.org tarafındaki ayar:

| Alan | Değer |
|---|---|
| Publisher | GitHubActions |
| Repository Owner | uzansadik |
| Repository | CadBridge |
| Workflow | publish.yml |
| Environment | production |

Depoda karşılık gelenler:

- `.github/workflows/publish.yml` — yalnızca `workflow_dispatch` ile elle
  tetikleniyor, push'ta otomatik yayın yok.
- GitHub ortamı `production` — OIDC jetonunun `environment` iddiası bunun
  adını taşıyor, politika ile eşleşmesi için şart.
- İş adımı `id-token: write` izni istiyor ve `NuGet/login@v1` eylemi
  geçici anahtarı `NUGET_API_KEY` çıktısı olarak veriyor.

Sürüm, iş açıklamasındaki girdiden geliyor; boş bırakılırsa proje
dosyasındaki `<Version>` değeri okunuyor. Yayından önce çözüm derleniyor ve
birim testleri koşuyor.

İlk yayından sonra politika **kalıcı** olarak etkinleşiyor. Politika
öncesinde geçici olarak etkin başlıyorsa (özel depolarda olduğu gibi) ve
yedi gün içinde yayın olmazsa kendiliğinden etkisizleşiyor.

**Yayın yapıldı.** 20 Aralık 2026'da `0.1.0-alpha.1` sürümü nuget.org'a
gönderildi; paket ve sembol paketi ikisi de `201 Created` aldı.

İlk deneme Linux koşucusunda başarısız oldu: kütüphane `net10.0-windows`
hedefliyor ve birim testleri COM'a dokunuyor, Linux koşucusu COM'u
çağıramıyor. Yayın işi Windows koşucusuna alındı ve test adımı
kaldırıldı; testler zaten her push'ta Windows'ta çalışan CI işinde
koşuyor.

## Ölçümlerin birim sistemi

CATIA'nın analiz değerlerinin birimleri IDL'de yazmıyor. Testler bunu
fiziksel tutarlılıkla doğruladı.

| Ölçüm | Birim | Nasıl doğrulandı |
|---|---|---|
| Kütle | kg | — |
| Hacim | mm³ | 769 782 692 mm³ = 0,76978 m³ |
| Islak alan | mm² | — |
| Ağırlık merkezi | mm, parçanın orijinine göre | Sonlu ve makul aralıkta |
| Atalet matrisi | kg·mm² | Simetrik, köşegen öğeleri pozitif, üçgen eşitsizliği sağlıyor |

**Birim çapraz kontrolü:** kütle, hacimden türetilen yoğunluğun parçanın
bildirdiği yoğunluğa (1000) otuz saniyede on dört basamak eşleşiyor.

```
Mass          : 769,7826921673064
Volume        : 769782692,1673167
Wet area      : 120272182,95996155
Gravity centre: 3587,597537356013, 0,9014261297557241, 2199,3438274604223
Inertia       : 1915010987,04541, 53287,70344233158, 347797209,4439674,
                53287,70344233158, 1362266236,3976252, 1018667,7628502947,
                347797209,4439674, 1018667,7628502947, 1493405373,9129212
Density from mass and volume: 999,9999999999867
```

Atalet matrisi simetrik çıktı: `Ixy = Iyx`, `Ixz = Izx`, `Iyz = Izy`. Bu
üç eşitlik, hem birim sistemini hem de SAFEARRAY marshalling'ini
doğruluyor; matris yanlış dizilseydi simetri bozulurdu.

## Yaşam döngüsü testleri

| Test | Sonuç |
|---|---|
| Çift Dispose | Sorunsuz, ikinci çağrı hata vermiyor |
| Dispose sonrası erişim | ObjectDisposedException |
| Başka thread'den erişim | InvalidOperationException |
| Snapshot oturum sonrası | Okunabiliyor, COM referansı taşımıyor |
| COM hatası HRESULT | Korunuyor |
| COM hatası asıl exception | Korunuyor |

Testler CATIA gerektirmiyor. `ComSession` ve `ComReference` içleriden erişilebilir (`InternalsVisibleTo`) ve COM nesnesi yerine yönetilen bir sahte nesne kullanılıyor. Sahte nesne `[ComImport]` arayüzünü yönetilen kodda uyguluyor, bu CATIA olmadan çağrı zincirinin tamamının denenmesini sağlıyor.

## Entegrasyon testleri

19 Aralık 2026'da canlı CATIA V5 B32 oturumuna karşı 5/5 geçti (18 s).

| Test | Sonuç |
|---|---|
| Çalışan uygulamaya bağlanma | Caption ve belge sayısı okunuyor |
| İki session, biri dispose edildiğinde | Diğeri çalışmaya devam ediyor, eski Document erişimi reddediliyor |
| Dispose sonrası Document, Product, koleksiyon | Üçü de ObjectDisposedException ile reddediliyor |
| Snapshot oturum sonrası | Okunabiliyor, özet hesabı tutarlı |
| Başka thread'den erişim | InvalidOperationException |

Entegrasyon testleri bir CATProduct açıkken çalışır. Ön koşul sağlanmazsa test açık bir mesajla başarısız olur, çünkü xunit v2 çalışma anında test atlamayı desteklemez.

## Bağlantı kopması senaryoları

Kesinti, `tests/CadBridge.Catia.UnitTests/Fakes/` altındaki yönetilen sahte COM nesnesiyle canlandırıldı. Kullanıcının canlı CATIA oturumuna hiç dokunulmadı.

| Senaryo | Sonuç |
|---|---|
| Aktif belge yok | `InvalidOperationException` ve "There is no active CATIA document." mesajı |
| Belge koleksiyonu yok | `InvalidOperationException` ve "CATIA did not return a document collection." mesajı |
| Kapatılmış belge | `RPC_E_DISCONNECTED` (0x80010108) korunuyor |
| Bağlantı kopması | HRESULT ve asıl exception korunuyor |
| Bir nesne başarısız | Oturumun geri kalanı çalışmaya devam ediyor |
| Hata sonrası dispose | Oturum yine düzgün dispose ediliyor |
| Bağlantı hatası sarmalama | `CatiaConnectionException` asıl exception'ı InnerException'da koruyor |

SDK değişikliği: `CatiaApplication.ActiveDocument` ve `Documents` daha önce COM nesnesi null döndüğünde `ArgumentNullException` fırlatıyordu. Artık durumu açıklayan bir `InvalidOperationException` veriyorlar. Bu bir hata yolu davranış değişikliğidir, imzalar değişmemiştir.

Ek olarak gerçek CATIA'dan gelen COM hatasının HRESULT'i korunduğu entegrasyon testinde doğrulandı. `Documents.Item(999999)` gerçek bir COM hatası üretir ve HRESULT değişmeden yukarı çıkar. `Documents.Item(0)` ise SDK'nın yönetilen sınır kontrolüyle `ArgumentOutOfRangeException` ile reddedilir.

CATIA'nın kendisinin çökmesi gibi gerçek bir sunucu ölümü canlı oturumda üretilemez, bu yüzden o kaynağın HRESULT'i ölçülmedi. SDK'nın sözleşmesi, sunucunun hatasını değiştirmeden iletmesi ve oturumu kullanılamaz hâle getirmemesidir; bu izole ortamda doğrulandı.

## Ürün ağacı performans ölçümü

İki ölçüm turu yapıldı. 1. tur yalnızca süre ve bellek ölçtü. 2. tur ayrıca COM çağrı profilini, oturum referans sayaçlarını ve CATIA process belleğini kapsadı.

| Alan | Değer |
|---|---|
| Tarih | 19 Aralık 2026, 01:19 ve 01:46 yerel saat |
| Commit | 1. tur: git deposu yoktu, "unavailable (not a git repository)". 2. tur: `6083daf` |
| SDK | 11.0.101, hedef net10.0-windows, çalışma zamanı .NET 10.0.16 |
| İşlem mimarisi | X64, RID win-x64 |
| CATIA | CNEXT.exe, kurulum yolundan çıkarılan sürüm belirteci B32 |
| Ölçülen belge | CATProduct. Belge adı ve dosya yolu rapora yazılmadı |
| İzlenen process | İstemci (CadBridge.ConsoleSample) ve ayrı sütunlarda CATIA process (CNEXT) |
| Tur sayısı | Senaryo A ve B için 1 ısınma ve 10 ölçüm. Profil için 1 ısınma ve 3 tur |
| Komut | `CadBridge.ConsoleSample.exe --benchmark --profile` |
| Rapor | `artifacts/benchmarks/benchmark-2026-12-18T22-19-42Z.*` ve `benchmark-2026-12-18T22-46-55Z.*` |

### Süre karşılaştırması

| Senaryo | Tur | GetTree medyan | min | maks | Ort. | Bağlantı medyan |
|---|---|---|---|---|---|---|
| A (tek bağlantı) | 1 | 12684 ms | 11834 ms | 18984 ms | 13907 ms | Yok |
| B (tur başına bağlantı) | 1 | 12988 ms | 11545 ms | 18565 ms | 14049 ms | 0,52 ms |
| A | 2 | 14935 ms | 11084 ms | 27530 ms | 16007 ms | Yok |
| B | 2 | 18353 ms | 12099 ms | 24887 ms | 17851 ms | 0,54 ms |

İkinci turda süreler daha yüksek ve dağılım daha geniştir. Bu CATIA'nın kendi iş yükünden kaynaklanıyor, istemciden değil. Aynı montajda tur süresi 11,1 s ile 27,5 s arasında değişti. Bu yüzden tek tur sonucu yeterli ölçüm değildir, medyan ve dağılım birlikte raporlanmalıdır.

### Ağaç özeti

| Tur özeti | Değer |
|---|---|
| Toplam düğüm (kök dâhil) | 1454 |
| Yaprak | 1251 |
| Ara düğüm | 203 |
| En büyük derinlik | 5 |
| En geniş dal | 77 çocuk |
| Farklı parça numarası | 338 |
| Ağaç imzası (SHA-256) | 172F71CA52E74DDA580813F709C882C872D14832FEBE3F4644CB4559C73C25D3 |

Tüm 20 turun imzası aynıdır. A ve B senaryoları aynı ağacı üretti. Süre karşılaştırması geçerli kabul edildi.

Ölçüm sınırları raporda `settings.measuredRegion` ve `settings.allocationRegion` alanlarıyla yazılıdır. Süre yalnızca `ProductDocument.GetTree()` çağrısını sarar. Özet hesabı, konsol yazımı ve dosya yazımı ölçülen bölgenin dışındadır. Zorla GC çalıştırılmamıştır. Ağaçlar turdan turra saklanmaz, yalnızca sayısal özet tutulur.

## COM çağrı profili

Profil, SDK çıkarıcısıyla **aynı sırada aynı COM çağrılarını** yapan bir gezgin kullanır. Gezgin aynı ağacı üretti, imzası `GetTree` imzasıyla birebir aynı. Ölçüm 3 tur ortalamasıdır.

| Çağrı | Tur başına çağrı | Toplam süre | Çağrı başına | Pay |
|---|---|---|---|---|
| `Products` | 1454 | 6170 ms | 1,415 ms | %46,39 |
| `Item` | 1453 | 2005 ms | 0,460 ms | %15,08 |
| `ReferenceProduct` | 1453 | 1483 ms | 0,340 ms | %11,15 |
| `Name` | 1454 | 1457 ms | 0,334 ms | %10,95 |
| `PartNumber` | 1454 | 1175 ms | 0,269 ms | %8,84 |
| `Count` | 1454 | 1010 ms | 0,231 ms | %7,59 |

| Alan | Değer |
|---|---|
| Tur süresi | 13304 ms |
| COM çağrılarında geçen süre | 13300 ms (%99,97) |
| Hiçbir çağrının kapsamadığı süre | 4,4 ms (%0,03) |
| Çağrı sayısı | 8722 |

Sonuç: ağaç kurulumunun ve yönetilen belleğin maliyeti ihmal edilebilir. Sürenin tamamı CATIA'nın IDispatch işlemlerinde. `Products` çağrısı tek başına en pahalısıdır, bu yüzden önce o incelenmelidir.

İlk ve soğuk çalışmada `Item` çağrısı 5,26 ms ortalama ile %33,9 pay almıştı. Sıcak durumda `Products` öne geçti. Fark, CATIA'nın ürün referanslarını diskten yüklediği ilk geçişi gösterir.

## Oturum referans takibi

`ComSession.Track` her izlenen referans için bir `ComReference` ve bir `WeakReference` üretip oturum düzeyinde bir listeye ekler. Sayaçlar `CatiaApplication.SessionStatistics` ve `CatiaObject.SessionStatistics` üzerinden okunur.

| Gösterge | Senaryo A (tek oturum) | Senaryo B (tur başına oturum) |
|---|---|---|
| Tur başına eklenen referans | 8722 | 8722 |
| Tur sonunda izlenen referans | 10218 ile 61060 arasında | 2640 ile 8728 arasında |
| Birikim | Var, sıkıştırma ile temizleniyor | Yok, sayaç sabit |
| Sıkıştırma sayısı | 7 ile 11 arasında | 6, sabit |
| Toplanmış referans sayısı | 42786 ve 42944'e çıktığı turlarda görüldü | 8724 |
| `GetTree` başına ayrılan bellek | 2,32 MB | 2,59 MB |

Her `GetTree` tam olarak 8722 referans izlemeye alır. Bu sayı COM çağrısı sayısıyla birebir aynıdır, yani düğüm başına 6 referans düşer. Senaryo A'da liste tur başına 8722 ile büyür ve yalnızca GC'nin ölü referansları toplamasından sonra sıkıştırma ile küçülür. Senaryo B'de her tur yeni oturum açıldığı için birikim olmaz.

Sonuç: referans birikimi oturum yaşam süresine bağlı bir maliyettir. Aynı oturumu uzun süre kullanan bir istemci, bellek sızıntısı olmasa bile referans listesi büyüyen bir istemci görür.

## CATIA process belleği

Karar: CATIA process belleği ölçülür ve ayrı sütunlarda tutulur. Process adı tahmin edilmez, canlı oturumun bildirdiği yürütülebilir dosya yolundan türetilir (`CNEXT.exe` → `CNEXT`). Rapor `catiaProcessName`, `catiaProcessMemoryMeasured` ve `catiaProcessUnavailableReason` alanlarını taşır ve izlenen process'i açıkça yazar.

İzlenen process için özel baytlar ve çalışma seti her turun sonunda ayrı sütunlara yazılır. Process çözümlenemezse sütunlar sıfır kalır ve neden raporda belirtilir.

## Belge türü kontrolü

`Document.IsProductDocument()` arayüz denetimi yapar ve CATIA'da `PartDocument` ile `DraftingDocument` de `ProductDocument` türevleri olduğu için tüm CAD belgelerinde doğru sonucu verir. Bu, "bu bir CATProduct montajı mı" sorusunu yanıtlamaz.

SDK'ya `Document.DocumentType` (belge adının uzantısından) ve `Document.IsAssemblyDocument()` eklendi. Ölçüm aracı artık `IsAssemblyDocument()` kullanır ve reddedilen belgede türü mesajda yazar. Mevcut `IsProductDocument()` imzası ve davranışı değiştirilmedi, yalnızca XML açıklamasına bu ayrım eklendi.

`Document` sınıfındaki `Path` özelliği `System.IO.Path` tipini gölgeler. Bu yüzden uzantı ayrıştırmasında tam nitelikli `System.IO.Path.GetExtension` kullanılmalıdır.

Uçtan uca doğrulama 19 Aralık 2026 02:04'te yapıldı. CATIA'da aktif belge bir CATPart yapıldığında `--benchmark` komutu "The active document is not a CATProduct (type 'CATPart'). Open the assembly to measure and run again." mesajıyla çıkış kodu 3 verdi. Hiçbir rapor yazılmadı ve hiçbir belge değişmedi.

Bu doğrulama sırasında ikinci bir eksik bulundu: senaryo B koruma yerine doğrudan `AsProductDocument()` çağırıyordu, bu yüzden aktif belge çalışma sırasında değişirse ham bir `InvalidOperationException` ile düşüyordu. Senaryo B artık aynı koruma yolunu kullanıyor ve anlaşılır bir mesaj veriyor.

## Dizinler ve ortam

- Proje kökü örneği `C:\Project\CadBridge`. Solution `CadBridge.slnx` olarak mevcut. CLI kaydında SDK 11.0.101, hedef ise net10.0-windows. ConsoleSample için x64 ve STAThread kullanıldı.
- Çalışma ağacı 19 Aralık 2026'da git deposu olarak başlatıldı ve `https://github.com/uzansadik/CadBridge` adresine **public** olarak push edildi. Lisans MIT, telif `Copyright (c) 2026 Sadık Uzan`. Dal `main`. Makineye özel `.claude/settings.local.json` kullanıcının global gitignore kuralıyla dışarıda bırakıldı ve yayımlanmadı.
- `src/CadBridge.Catia/` tek SDK projesi. `Interop/Interfaces/` altında ICom* sözleşmeleri, `Interop/` altında NativeMethods, ComRuntime, ComSession, ComReference<T> ve IComReference bulunuyor.
- `CatiaApplication.cs`, `CatiaObject.cs`, `CatiaSessionStatistics.cs`, `Collections/CatiaCollection.cs`, `Documents/{Document,DocumentCollection,ProductDocument}.cs`, `Products/{Product,ProductCollection,ProductTreeNode,ProductTreeSummary,ProductTreeExtractor}.cs` ve `Exceptions/CatiaConnectionException.cs` kullanılan sınıflar.
- `samples/CadBridge.Catia.ConsoleSample/Benchmark/` altında ölçüm aracı: `BenchmarkOptions`, `BenchmarkCommandLine`, `BenchmarkReport`, `BenchmarkRunner`, `BenchmarkReportWriter`, `RepositoryLocator`, `CallProfiler`, `ProductTreeProfiler` ve `CatiaProcessMonitor`.
- `src/CadBridge.Catia/CadBridge.Catia.csproj` içinde `InternalsVisibleTo` ile `CadBridge.Catia.UnitTests` projeye açıktır. Bu yalnızca test içindir, public API'yi etkilemez.
- `tests/CadBridge.Catia.UnitTests/` altında `ProductTreeSummaryTests`, `ComSessionStatisticsTests`, `CatiaLifecycleTests` ve `StaTestRunner` var. `tests/CadBridge.Catia.IntegrationTests/` altında `CatiaSessionIntegrationTests` var.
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

Oturumun referans sayaçları da okunabilir. Bu, uzun ömürlü oturumlarda referans birikimini izlemek için kullanılır.

```csharp
var statistics = app.SessionStatistics;

Console.WriteLine(statistics.TrackedReferenceCount);
Console.WriteLine(statistics.DeadReferenceCount);
Console.WriteLine(statistics.CompactionCount);
```

## B32 hızlı başvuru

Aşağıda yalnızca konuşmada sağlanan IDL'den seçilmiş üyeler var. Tablo tam sözleşme veya tüm üyelerin test edildiği anlamına gelmez. DISPID değerleri hexadecimal yazılmıştır.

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
| Connect ve getter'lar | CATIA V5 B32 üzerinde Caption, FullName, Visible ve pencere değerleri okundu. |
| Document | ActiveDocument, Name, FullName, Saved, ReadOnly, katman ve filtre okundu. Bazı belgelerde Path boştu. |
| Collections | İndeks ve isim erişimi, Count, foreach ve LINQ çalıştı. Bir oturumda 249 belge listelendi. 248 CATPart ve 1 CATProduct. |
| Product Tree | Recursive okuma örneğinde 1.043 satırlık kesitte 915 yaprak, 128 ara düğüm, 250 farklı PartNumber vardı. Tam ağacın sayıları bilinmiyor. Satır, belge, instance ve benzersiz referans sayıları ayrı kavramlardır. |
| Ölçülen tam ağaç | 19 Aralık 2026 ölçümünde 1454 düğüm, 1251 yaprak, 203 ara düğüm, en büyük derinlik 5, en geniş dal 77 çocuk, 338 farklı parça numarası. 20 turun tamamı aynı SHA-256 imzasını verdi. |
| Dispose | Konsolda 249 belge görüldü. Dispose sonrası eski Document.Name erişimi ObjectDisposedException ile reddedildi. Yeniden bağlantı başarılı oldu. Bu test bellek sızıntısı olmadığını kanıtlamaz. |
| Ölçüm aracı | `--benchmark` modu CATIA B32 üzerinde çalıştı. 1 ısınma ve senaryo başına 10 ölçüm. Senaryo A ve B aynı ağacı üretti, karşılaştırma geçerli. |
| COM çağrı profili | Aynı ağacı üreten gezginle ölçüldü. Sürenin %99,97'si COM çağrılarında. `Products` çağrısı %46,39 ile en pahalısı. |
| Oturum referans takibi | Her `GetTree` 8722 referans izlemeye alıyordu. `699d2f9` optimizasyonuyla bu sayı 4361'e indi, ağaç imzası birebir aynı kaldı. |
| Ölçülen bellek | `GetTree` başına 2,32 MB (A) ve 2,59 MB (B) ayrılan yönetilen bellek. Yönetilen yığın ve istemci özel baytları tur tur artmak yerine salındı. Tek başına sızıntı kanıtı değildir. |
| CATIA process belleği | CNEXT processi canlı oturumun yürütülebilir yolundan çözümlendi ve ayrı sütunlarda ölçüldü. |
| Belge türü kontrolü | Açık bir CATPart üzerinde koruma yolu doğru şekilde reddedildi. `IsProductDocument()` bir CATPart için False döndü. `IsAssemblyDocument()` uzantıya göre ayırıyor. |
| Uçtan uca koruma yolu | CATIA'da aktif belge bir CATPart yapıldığında ölçüm "The active document is not a CATProduct (type 'CATPart')" mesajıyla çıkış kodu 3 ile durdu. Hiçbir rapor yazılmadı, hiçbir belge değişmedi. |
| Oturum sonrası CATIA | Ölçüm sonrasında CNEXT.exe çalışmaya devam etti, PID değişmedi. Belgeye yazma veya kapatma çağrısı yapılmadı. |
| Birim testleri | `tests/CadBridge.Catia.UnitTests` içinde `ProductTreeSummaryTests`, `ComSessionStatisticsTests`, `CatiaLifecycleTests` ve `ComFailureScenarioTests` ile 26 gerçek test var. Toplam 27 test geçti. CATIA gerekmiyor. |
| Entegrasyon testleri | `tests/CadBridge.Catia.IntegrationTests` içinde `CatiaSessionIntegrationTests` ile 7 test var. 19 Aralık 2026'da canlı CATIA B32 oturumuna karşı 7/7 geçti (21 s). |
| Açık doğrulamalar | Start, yanlış thread, eşzamanlı iki session, CATIA'nın dışarıdan kapanması, setter'lar, Open/Add/SaveAs/ExportData, montaj değişiklikleri ve diğer CATIA sürümleri. |
| Açık doğrulamalar (ölçüm) | `Products` çağrısının CATIA tarafındaki nedeni. `ComSession.Track` maliyetini düşüren optimizasyon. Aktif belgenin hiç bulunmadığı durum. |

## Daha önce çözülen sorunlar

- NU5019 için paket README yolunu kontrol et. Şablon Class1.cs yerine gerçek tipleri kullan.
- CS0102 için Item metodu ile indexer metadata adlarını ayır.
- CS1729 ve CS7036 için constructor zincirini birlikte değiştir. ProductDocument üç parametre alır (session, document, productDocument). Çoğu wrapper iki parametre alır (session, com).
- CS1674 için CatiaApplication IDisposable uygular. CS0121 için CatiaApplication sınıfının yanlışlıkla CatiaCollection.cs içinde de tanımlanmadığını kontrol et.
- Eski _com alanıyla yeni ComReference<T> desenini karıştırma. Her yeni wrapper aynı session'ı taşımalı.
- CS1061 için `Document.Path` özelliği `System.IO.Path` tipini gölgeler. Uzantı ayrıştırmasında tam nitelikli ad kullan.

Yeni ölçüm eklerken tarih, commit, ortam, komut, sonuç ve test kapsamını birlikte kaydet. Ham CAD ağacını belgeye yapıştırma.
