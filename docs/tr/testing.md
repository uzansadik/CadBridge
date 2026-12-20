---
lang: tr
---

# Test stratejisi

Kütüphanenin iki test projesi ve farklı işleri var.

| Proje | CATIA gerekir mi | Adet | Amacı |
|---|---|---|---|
| `tests/CadBridge.Catia.UnitTests` | Hayır | 65 | Yaşam döngüsü kuralları, hata sözleşmesi, ağaç özeti, gruplama kuralı, görüntüleme ve topoloji marshalling'i |
| `tests/CadBridge.Catia.IntegrationTests` | Evet | 37 | Canlı oturuma karşı gerçek davranış |

## Birim testleri

Birim testleri hiçbir zaman CATIA ile konuşmaz. Yönetilen kuralları sınarlar:
dispose semantiği, thread denetimi, hata yayılımı, ağaç özeti ve BOM
gruplaması.

### Yönetilen sahte nesne

COM sözleşmeleri `internal` olduğu için proje, birim test projesine
`InternalsVisibleTo` verir. Bu, bir testin bir `ComSession` kurup COM nesnesi
yerine **yönetilen bir sahte nesne** sarmalamasına izin verir:

```csharp
internal sealed class FakeComDocument : IComDocument, IComAnyObject
{
    public string Name { get; set; } = "Fake";
    ...
}
```

Bir `[ComImport]` arayüzü yönetilen kodda uygulanabilir, böylece COM sunucusu
olmadan çağrı zincirinin tamamı sınanır. Sahte nesne hata durumuna
geçirilebilir:

```csharp
document.Fail(new FakeComException(
    "The server is not available.",
    0x80010020,
    cause));
```

Hata senaryolarının tekrarlanabilir olmasını sağlayan şey budur. Gerçek bir
sunucu ölümü CATIA sürecini sonlandırmayı gerektirirdi; sahte nesne aynı
gözlemlenebilir davranışı, kullanıcı oturumuna dokunmadan üretir.

### Birim testleri neyi doğrular

| Alan | Doğrulanan |
|---|---|
| Oturum yaşam döngüsü | Çift dispose zararsız; dispose sonrası erişim `ObjectDisposedException`; hata sonrası dispose çalışıyor |
| Thread sahipliği | Başka thread'den erişim `InvalidOperationException`; oturum kurucusu STA olmayan thread'i kabul etmiyor |
| Hata sözleşmesi | HRESULT korunuyor; asıl exception inner exception olarak korunuyor; hata veren bir nesne oturumu bozmuyor |
| Eksik nesneler | Aktif belge ve belge koleksiyonu yokken okunabilir mesajlar üretiliyor |
| Ağaç özeti | Düğüm, yaprak, ara düğüm ve derinlik sayıları; kök sayılıyor; imza kararlı ve sıra, ad, parça numarası veya revizyon değişince değişiyor |
| BOM gruplaması | Tekrar eden referanslar tek satırda kullanım adediyle birleşiyor; farklı revizyonlar ayrı kalıyor; aynı instance adı farklı referanslarda ayrı kalıyor; kök satır değil; çözümlenemeyen referans kendi satırında |
| Referans takibi | Sayaçlar her izlenen referansı, toplananları ve sıkıştırmaları bildiriyor |
| Görüntüleme | Bakış noktası koordinatları üç değerini koruyor; kamera verilen vektör ve açıyla taşınıyor ve dönüyor; altı enum gidiş-dönüş yapıyor; ışık kaynağı koleksiyonu ekliyor ve kaldırıyor |
| Topoloji | Sınır etiketiyle okunuyor, yüz ve düzlem yüz olarak tanınıyor, kökeni ve eksenleri üç değerini koruyor |

## Entegrasyon testleri

Entegrasyon testleri canlı bir CATIA oturumunu sürer. Lisanslı bir CATIA V5
kurulumu ve açık bir CATProduct belgesi gerekir.

### Testler sıralı çalışır

Bu derlemedeki bütün testler aynı CATIA oturumunu sürer ve CATIA tek iş
parçacıklı bir apartment'ta çalışır. Bu yüzden derleme test paralelleştirmesini
kapatır:

```csharp
[assembly: CollectionBehavior(DisableTestParallelization = true)]
```

Bu olmadan bir test sınıfı, başka bir sınıf belge okurken aktif belgeyi
değiştirebilir veya bir belgeyi kapatabilir. Bu, öznitelik eklenmeden önce
dört kafa karıştırıcı başarısızlığa yol açmıştı.

### Ön koşullar

Aktif belge CATProduct olmayan testler, durumu açık bir mesajla başarısız
olur. xunit v2 testi çalışma anında atlayamadığı için sessiz bir başarı yerine
açık bir başarısızlık kullanılır.

### Entegrasyon testleri neyi doğrular

| Test | Doğrulanan |
|---|---|
| `Connect_ExposesTheRunningApplication` | Caption ve belge sayısı okunabiliyor |
| `TwoSessions_StayIndependentAfterOneIsDisposed` | İki session, biri dispose edildi, diğeri kullanılabilir; eski belge reddediliyor |
| `DisposedSession_RejectsDocumentProductAndCollectionAccess` | Dispose sonrası belge, ürün ve koleksiyon erişimlerinin tümü reddediliyor |
| `Snapshot_StaysReadableAfterTheSessionEnds` | Anlık görüntü oturumdan sonra yaşıyor, özeti tutarlı |
| `Sessions_RejectAccessFromAnotherThread` | STA thread'de oluşturulan session başka thread'den erişimi reddediyor |
| `AnIndexBelowOne_IsRejectedByTheSdk` | Yönetilen indeks koruması çalışıyor |
| `AnOutOfRangeIndex_KeepsTheComHResult` | Gerçek bir CATIA hatası HRESULT'ini koruyor |
| `DocumentLifecycle_WorksOnTemporaryFiles` | Geçici kopyalar üzerinde Add, SaveAs, Open, Read, NewFrom, SaveAs ve yeniden açma |
| `StepExport_WritesAFileFromATemporaryCopy` | Dışa aktarım boş olmayan bir dosya üretiyor |
| `ProductMetadata_CanBeWrittenAndReadBack` | Metadata setter'ları geri okunabilir |
| `InstanceDescription_IsOnlyWrittenOnAComponent` | `DescriptionInst` yalnızca bileşene uygulanıyor |
| `InstanceName_CanBeChanged` | Instance adı setter'ı çalışıyor |
| `Components_CanBeAddedAndRemoved` | Bileşen eklenip kaldırılabiliyor |
| `RepeatedReferences_AreCountedAsUsageAndAsOneReference` | Bir referansın iki instance'ı kullanım adedi 2 ile tek satır üretiyor |
| `Catia_KeepsPartNumbersUniqueInADocument` | CATIA parça numaralarını benzersizleştiriyor ve çakışan yazmayı yok sayıyor |
| `Viewer3D_ReadsTheViewpointOfTheActiveViewer` | Köken, bakış ve yukarı yönü üç değerini koruyor; sınırlar ve modlar okunabiliyor |
| `Viewer3D_WritesTheViewpointBackUnchanged` | Bakış noktası setter'ları gidiş-dönüş yapıyor |
| `Viewer3D_MovesAndRotatesTheCamera` | Translate ve Rotate görüntüleyiciye ulaşıyor; sonrasında sahne yeniden çerçeveleniyor |
| `Document_ExposesItsCameras` | Belgenin kamera koleksiyonu okunabiliyor ve bir kamera oluşturulabiliyor |
| `Shapes_ReturnTheirBoundariesByLabel` | Bir şeklin yüz, kenar ve köşeleri etiketleriyle erişilebilir |

### CAD test verisi

Bazı testler bilinen geometriye sahip bir parça istiyor. Dosyalar depoya
girmeyen bir `cad` klasöründe duruyor. Klasör `CADBRIDGE_TEST_DATA` ortam
değişkeninden okunuyor, yoksa depo kökündeki `cad` klasörü kullanılıyor.

| Dosya | İçerik | Beklenen |
|---|---|---|
| `Box.CATPart` | Tek Pad özellikli PartDesign gövde, 20 x 30 x 40 mm dikdörtgen prizma | 8 köşe, 12 kenar, 6 yüz |
| `Cylinder.CATPart` | Tek Pad özellikli PartDesign gövde, 30 mm çap, 50 mm yükseklikte silindir | 2 köşe, 3 kenar, 3 yüz, biri silindirik |
| `Assembly.CATProduct` | Kutu, silindir ve kutunun ikinci instance'ı | Kök dâhil 4 düğüm, 3 instance, 2 referans |

Dosyaların kuralları:

- Birim milimetre.
- Gövdenin adı `PartBody`, sketch'in adı `Sketch.1`, Pad'in adı `Pad.1`.
- Parça numaraları `BOX-001` ve `CYL-001`.
- Montaj parçalarını **göreli** yol ile referans vermeli, böylece klasör
  taşınabilir.

Dosyasını bulamayan bir test, aradığı klasörü adıyla belirterek başarısız
olur. Bu bilinçli bir tercih: sessiz bir başarı eksik bir testi gizler.

### İzolasyon

Oturuma dokunan her test:

- yalnızca sonra silinen benzersiz bir geçici dizine yazar,
- var olan hiçbir dosyaya yazmaz,
- belgelerini `finally` bloğunda kapatır, böylece başarısız bir koşum hiçbir
  şey açık bırakmaz,
- bittiğinde açık belge sayısının değişmediğini doğrular.

Dışarıdan bir kaynak dosyası gereken test, dosyayı
`CADBRIDGE_STEP_SOURCE` ortam değişkeninden alır; böylece depoda makineye özel
bir yol tutulmaz.

## Testleri çalıştırmak

```powershell
# CATIA gerekmez.
dotnet test tests/CadBridge.Catia.UnitTests -c Release

# Açık bir CATProduct ile çalışan CATIA gerekir.
dotnet test tests/CadBridge.Catia.IntegrationTests -c Release

# Tek bir senaryo.
dotnet test tests/CadBridge.Catia.IntegrationTests -c Release `
  --filter "FullyQualifiedName~DocumentLifecycle"
```

Çözümü derleyip paketleyen tek adım:

```powershell
dotnet build CadBridge.slnx -c Release
dotnet pack src/CadBridge.Catia -c Release -o artifacts/packages
```

## Test altyapısı hakkında bir not

Entegrasyon projesi daha önce hiçbir zaman gerçekten test çalıştırmamıştı.
Üretilmiş `nuget.g.props` dosyasında NuGet paket kökü `NuGetPackageRoot`
yerine `_NuGetPackageRoot` altında tutuluyordu; bu yüzden
`Microsoft.NET.Test.Sdk` import'u hiç çözülmüyor, `IsTestProject` boş
kalıyor, `OutputType` `Library` olarak çözülüyor ve test platformu çıktıya
hiç kopyalanmıyordu. `dotnet test` projeyi derliyor ve sessizce çıkıyordu.

Proje dosyası doğruydu; yalnızca bayat `obj/` durumu yanlıştı. Zorla restore
düzeltti. `obj/` yok sayıldığı için bu durum depoyla taşınmaz, ancak yeni bir
makinede testlerden önce bir `dotnet restore` gerekir.

## Sonraki okuma

- [Yaşam döngüsü ve hatalar](lifecycle-and-errors.md) — testlerin sabitlediği davranış
- [Genel bakış](overview.md) — kütüphane tek sayfada
