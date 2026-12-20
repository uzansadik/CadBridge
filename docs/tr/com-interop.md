---
lang: tr
---

# COM katmanı

## CATIA'nın otomasyon modeli

CATIA V5, uygulama modelini klasik COM üzerinden sunar. Her erişilebilir
nesne bir `IDispatch` uygular; her üye bir DISPID ile adreslenir. Tip
bilgisi ayrı tip kitaplıklarında (TLB) durur ve nesnenin hangi arayüzleri
desteklediği yalnızca çalışma zamanında sorulabilir.

Bu model .NET'te üç yoldan kullanılabilir:

| Yol | Sonuç |
|---|---|
| `dynamic` veya `Type.InvokeMember` | Tip güvenliği yok, hata çalışma zamanına kalır |
| Tip kitaplığından kod üretimi (tlbimp, TlbExp) | Harici Interop assembly bağımlılığı, üretilen kod şişer |
| Elle yazılmış sözleşmeler | Tam kontrol, sıfır bağımlılık, doğrulanabilir DISPID'ler |

CadBridge üçüncü yolu seçer. Sözleşmeler `src/CadBridge.Catia/Interop/Interfaces`
altında, her biri `internal` olacak şekilde yazılmıştır.

## Tip kitaplıkları

CATIA V5 B32 kurulumunda otomasyon tip kitaplıkları şu klasörde durur:

```
C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\
```

| Dosya | İçerik |
|---|---|
| `PSTypeLib.tlb` | Ürün yapısı: `Product`, `Products`, `Publication`, `ProductDocument` |
| `InfTypeLib.tlb` | Ortak arayüzler: `AnyObject`, `Document`, `Application`, `Selection` |
| `MecModTypeLib.tlb` | Parça modülü: `PartDocument`, `Part`, `Bodies` |

## DISPID'ler nasıl doğrulandı

Interop kuralları, GUID, DISPID ve enum değerlerinin **tahmin edilmemesini**
şart koşar. Bu yüzden DISPID'ler kaynaktan okunmuştur.

Örnek programın `--type-lib` modu, tip kitaplığını okuyup arayüz üyelerini
DISPID ve invoke türüyle listeler. Bu, OleView'ın yaptığının scriptable
hâlidir; yalnızca okur ve kod üretmez.

```powershell
CadBridge.ConsoleSample.exe --type-lib `
  "C:\Program Files\Dassault Systemes\B32\win_b64\code\bin\PSTypeLib.tlb" `
  --interface Product
```

Bu çıktı, `Product` arayüzünün hangi üyelerinde `put` (yazma) erişimi
olduğunu doğrudan gösterir:

```
=== Product ===
Kind: TKIND_DISPATCH
  0x6005000B get    PartNumber (0 params)
  0x6005000B put    PartNumber (1 params)
  0x6005000D get    Revision (0 params)
  0x6005000D put    Revision (1 params)
  ...
```

Aynı tip kitaplığı, `IComAnyObject` sözleşmesindeki `Name` alanının da
yazılabilir olduğunu doğruladı (0x60040002 hem `get` hem `put`).

### Tam IDL dökümleri

Sonradan yazılan modüller için tip kitaplığının tamamı OleView ile IDL
olarak döküldü ve oradan okundu. Dökümler UTF-16 kodlanmış, aranmadan
önce dönüştürülmeleri gerekiyor.

```powershell
Get-ChildItem *.IDL | ForEach-Object {
    $text = [System.IO.File]::ReadAllText(
        $_.FullName,
        [System.Text.Encoding]::Unicode)

    [System.IO.File]::WriteAllText(
        [System.IO.Path]::ChangeExtension($_.Name, "utf8.idl"),
        $text,
        (New-Object System.Text.UTF8Encoding($false)))
}
```

IDL, okuyucunun gösteremediği üç şey için kaynaktır:

- arayüzün **türü**: `dual`, `odl` ya da `oleautomation`
- parametrenin **yönü**: `[in]`, `[out]` ya da `[in, out]`
- parametrenin **tipi**: `VARIANT_BOOL` ve `SAFEARRAY(VARIANT)` dahil

Bu ayrım bir sözleşmeyi zaten düzeltti. `PartServices` IDL'de `odl, dual,
oleautomation` olarak tanımlı, yani IDispatch üzerinden çağrılabilir.
Sözleşme eski tip vtable arayüzü olarak yazılmıştı; bu, IDispatch'in dört
yuvasını atlayıp her çağrıyı o kadar kaydırıyordu.

### .NET COM bağlayıcısının iki kuralı

.NET'in bağlayıcısı COM'un kendisinden daha katı. İki kural gerçek zaman
 harcayarak bulundu.

**Dönüş tipi, nesnenin uygulamadığı bir arayüz olamaz.** Parça servislerinin
`GetSubElements` üyesi bir referans koleksiyonu döndürüyor. Bu koleksiyon
sözleşmenin dönüş tipi olarak yazıldığında çağrı **CATIA'ya ulaşmadan**
`DISP_E_PARAMNOTFOUND` ile düşüyor:

```
System.OleAutBinder.ChangeType(Object value, Type type, CultureInfo cultureInfo)
System.RuntimeType.ForwardCallToInvokeMember(...)
```

Bağlayıcı dönen nesneyi bildirilen tipe çeviriyor ve bir COM arayüzü için
bunu yapamıyor. Dönüş tipini `object` yapıp sonucu sarmalayıcıda çevirmek
çalışıyor.

**Argüman `object` ya da nesnenin zaten uyguladığı bir arayüz olabilir.**
Aynı `ChangeType` çağrısı argümanlar için de çalışıyor. Argüman zaten
bildirilen tipteyse hiç dokunmuyor; bu yüzden `object` ve tipli arayüz
ikisi de geçiyor.

**Bir üye, arayüzü olmadan da çağrılabilir.** Bazı CATIA nesneleri kendi
arayüzünü değil, koleksiyon arayüzünü yanıtlıyor. Parça servislerinin
döndürdüğü referans koleksiyonu böyle bir nesne: referans arayüzüne yapılan
sorgu `E_NOINTERFACE` ile başarısız oluyor. `Item` üyesi yine nesnenin
üzerinde ve DISPID'si yine duruyor, bu yüzden kütüphane o tek üyeyi adıyla
çağırıyor. Public API strongly typed kalıyor; yalnızca bu tek yer adla
çağırıyor.

## Sözleşmeler

| Sözleşme | IID | Kapsam |
|---|---|---|
| `IComAnyObject` | 7FAFF68C-2E6A-0000-0280-020AEF000000 | `Application`, `Parent`, `Name`, `GetItem` |
| `IComCollection` | 91D1D553-495C-11D1-A26E-0000F87546FD | `Name`, `Count`, `GetItem` |
| `IComApplication` | 7D2C8116-DC44-0000-0280-030BA6000000 | `Documents`, `ActiveDocument`, `Caption`, `Visible` ve diğerleri |
| `IComDocuments` | 7FBD9BE6-3CBE-0000-0280-030BA6000000 | `Add`, `Item`, `Open`, `Read`, `NewFrom` |
| `IComDocument` | 7FBD9D5A-CFBA-0000-0280-030BA6000000 | `FullName`, `Path`, `Saved`, `Save`, `SaveAs`, `ExportData`, `Close` |
| `IComProductDocument` | C9090BFC-5B42-11D1-A124-080009DCA4AE | `Product` |
| `IComProduct` | 180C7AA4-5B43-11D1-A124-080009DCA4AE | `Products`, `PartNumber`, `Revision`, `ReferenceProduct`, `Update` |
| `IComProducts` | 01B73398-5B43-11D1-A124-080009DCA4AE | `AddComponent`, `AddNewProduct`, `Remove`, `Item` |

Sonradan yazılan modüller de aynı kuralları izliyor. Sözleşmeleri ve
IDL'den okunan üyeleri:

| Sözleşme | IID | Kapsam |
|---|---|---|
| `IComPart` | D402D912-39A4-11D1-A26C-0000F87546FD | `Bodies`, `HybridBodies`, `GeometricElements`, `AxisSystems`, `OriginElements`, `Parameters`, `Relations`, `Constraints`, `Density`, `ShapeFactory`, `FindObjectByName`, `CreateReferenceFromGeometry` |
| `IComShapes` | 4865577D-3FF7-11D1-A26C-0000F87546FD | `Item`, `GetBoundary` |
| `IComSketches` | 680371C6-3B2B-11D1-A26C-0000F87546FD | `Item`, `GetBoundary` |
| `IComBoundary` | 58B6ADE0-1BAE-11D6-8060-0010B5D44AB2 | `Face`, `Edge` ve `Vertex` tiplerinin tabanı |
| `IComPlanarFace` | 1B7551D0-1BE1-11D6-8060-0010B5D44AB2 | `GetOrigin`, `GetFirstAxis`, `GetSecondAxis` |
| `IComCylindricalFace` | 29A45170-31F0-11D6-8066-0010B5D44AB2 | `GetOrigin`, `GetDirection` |
| `IComRectilinearEdge` | 339F6470-31F1-11D6-8066-0010B5D44AB2 | `GetOrigin`, `GetDirection` |
| `IComViewer` | 80BA5F08-1DAB-0000-0280-030BA6000000 | `FullScreen`, `Width`, `Height`, `Update`, `Reframe`, `ZoomIn`, `ZoomOut`, `CaptureToFile`, `NewCamera`, `Activate` |
| `IComViewer3D` | 7F8C8382-D814-0000-0280-030BA6000000 | `Viewpoint3D`, `Translate`, `Rotate`, `LightSources`, `LightingIntensity`, `LightingMode`, `NavigationStyle`, `RenderingMode`, `NearLimit`, `FarLimit`, `ClippingMode`, `Foggy`, `Ground` |
| `IComViewpoint3D` | 809B55CA-39CC-0000-0280-030BA6000000 | `GetOrigin`, `FocusDistance`, `GetSightDirection`, `GetUpDirection`, `ProjectionMode`, `Zoom`, `FieldOfView` |
| `IComCamera` | 80BA687F-12CE-0000-0280-030BA6000000 | `Type` |
| `IComPartServices` | 116B88F3-C75A-4DEB-88E8-3E3B8FDFA215 | `GetSubElements`, `GetNearSubElements` |

Örnek DISPID'ler:

| Üye | DISPID |
|---|---|
| `Application.Documents` | 0x60050000 |
| `Application.ActiveDocument` | 0x60050001 |
| `AnyObject.Name` | 0x60040002 |
| `Collection.Count` | 0x60040004 |
| `Document.FullName` | 0x60050000 |
| `Document.SaveAs` | 0x60050014 |
| `Document.ExportData` | 0x60050015 |
| `Document.Close` | 0x60050016 |
| `Product.Products` | 0x60050000 |
| `Product.PartNumber` | 0x6005000B |
| `Product.Revision` | 0x6005000D |
| `Product.ReferenceProduct` | 0x6005001F |
| `Products.Item` | 0x60050005 |
| `Products.Remove` | 0x60050004 |

## Apartment kuralları

CATIA tek iş parçacıklı bir apartment'ta çalışır. Bir oturum **yalnızca
onu sahiplenen thread'de** kullanılabilir. Kütüphane bunu üç noktada
uygular:

1. `ComSession` kurucusu, thread'in `ApartmentState.STA` olmasını şart koşar.
   Değilse `InvalidOperationException` fırlatır:
   *"CATIA sessions must be created on an STA thread."*
2. Her COM erişimi `ComReference.Value` üzerinden geçer ve
   `ComSession.VerifyAccess()` çağrılır. Bu, hem thread sahipliğini hem de
   dispose durumunu denetler.
3. `CatiaApplication.Connect()` STA olmayan bir thread'de çağrılırsa
   yukarıdaki hata mesajıyla karşılaşır. Bu davranış birim testiyle
   sabitlenmiştir.

Thread pool thread'leri MTA'dır. Bu yüzden şu desen **çalışmaz**:

```csharp
// Hata verir: "CATIA sessions must be created on an STA thread."
await Task.Run(() => CatiaApplication.Connect());
```

Doğru desen, işi kendi STA thread'inde çalıştırmaktır:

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
```

## Oturum ve referans takibi

`ComSession` iki iş yapar: thread sahipliğini doğrular ve izlenen COM
referanslarını sayar.

Her izlenen referans bir `ComReference` nesnesidir. `ComReference` bir COM
nesnesini tutar ve erişimden önce oturumu doğrular. Oturumun kendi
referans listesi **zayıf** referanslardan oluşur: sarmalayıcı nesnesi
toplanmışsa referans da ölür ve listeden sıkıştırma ile çıkarılır.

Bu zayıf referans listesi iki işe yarar:

- Kısa ömürlü sarmalayıcıların RCW'lerini canlı tutmaz. Uzun ömürlü bir
  oturumda referans listesi sonsuza kadar büyümez.
- Oturum dispose edildiğinde bütün referanslar temizlenir ve COM
  referansları bırakılır.

Sayılar `CatiaApplication.SessionStatistics` ve
`CatiaObject.SessionStatistics` ile okunur:

| Sayaç | Anlamı |
|---|---|
| `TrackedReferenceCount` | Şu anda izlenen referans sayısı |
| `TotalTrackedCount` | Oturumun ömrü boyunca izlenen toplam referans |
| `LiveReferenceCount` | Sahibi hâlâ yaşayan referans sayısı |
| `DeadReferenceCount` | Toplanmış ama sıkıştırmayı bekleyen referans |
| `CompactionCount` | Sıkıştırma sayısı |
| `RemovedReferenceCount` | Sıkıştırmayla kaldırılan referans sayısı |

### Tek referans ilkesi

Her sarmalayıcı, sarıp sarmaladığı COM nesnesini **bir kez** izler. Türetilmiş
sınıflar kendi arayüzlerine izlenen değerin cast'iyle ulaşır:

```csharp
public abstract class CatiaObject
{
    private readonly ComReference _reference;   // tek izleme

    public string Name
    {
        get => ((IComAnyObject)_reference.Value).Name;
        set => ((IComAnyObject)_reference.Value).Name = value;
    }

    protected TView View<TView>() where TView : class
        => (TView)_reference.Value;
}
```

Bu ilke ölçülebilir bir kazanç sağladı: 1454 düğümlük bir ağaçta izlenen
referans sayısı 8722'den 4361'e indi, yani yarıya düştü. Ayrıntı ve ölçüm
[ölçüm belgesinde](measurement-and-performance.md).

## Yaşam döngüsü

| Olay | Sonuç |
|---|---|
| `session.Dispose()` | Bütün referanslar temizlenir, COM referansları bırakılır |
| `session.Dispose()` sonrası erişim | `ObjectDisposedException` |
| `session.Dispose()` sonrası `GetStatistics()` | Çalışır, `IsDisposed` true döner |
| Başka thread'den erişim | `InvalidOperationException` |
| Çift `Dispose()` | Sorunsuz |

`Dispose` **CATIA'yı kapatmaz** ve **açık belgeleri kapatmaz**. CATIA'yı
kapatmak isteyen tüketici açıkça `Quit()` çağırır.

## SAFEARRAY sınırı

CATIA koordinat, yön ve eksen verilerini `SAFEARRAY(VARIANT)` olarak taşır.
IDL bu parametreleri `[in, out]` olarak işaretler: çağıran diziyi verir, çağıran
diziyi **yeniden boyutlandırabilir**.

C# tarafında bunu `object[]` ile geçirmek **sessizce veri kaybettirir**. Çağrı
başarılı olur, hata vermez, ama dizi sıfırlarla dolar:

| İmza | Sonuç |
|---|---|
| `[In, Out] object[]` | Çağrı başarılı, **değerler sıfır gelir** |
| `ref object[]` | Değerler **doğru gelir** |

Gerçek CATIA B32 oturumunda ölçüldü. Absolute Axis System için:

| Değer | `object[]` | `ref object[]` |
|---|---|---|
| X vektörü | 0, 0, 0 | **1, 0, 0** |
| Y vektörü | 0, 0, 0 | **0, 1, 0** |
| X ekseni | 0, 0, 0 | **1, 0, 0** |

Dizi baştan doğru boyutta ayrılmış olsa bile. Bu yüzden kütüphane bu
deseni `SafeArray` yardımcısında toplar ve her SAFEARRAY çağrısını `ref` ile
yapar.

## Hata sözleşmesi

COM hataları olduğu gibi yukarı çıkar. Kütüphane HRESULT'i ve asıl
exception'ı değiştirmez, maskelemez:

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    // ex.HResult ve ex.InnerException korunmuştur.
}
```

`CatiaConnectionException` yalnızca oturum kurulamadığında kullanılır ve
asıl hata nedeni `InnerException` olarak taşınır.

Yönetilen tarafta yakalanan iki durum özel bir mesajla bildirilir:

| Durum | Hata |
|---|---|
| Aktif belge yok | `InvalidOperationException`: *"There is no active CATIA document."* |
| Belge koleksiyonu yok | `InvalidOperationException`: *"CATIA did not return a document collection."* |

Bu iki mesajın eklenmesinin nedeni ham davranışın `ArgumentNullException`
vermesiydi; bu, kullanıcıya "hangi durum oluştu" bilgisini vermiyordu.

Ayrıntılı hata senaryoları için [yaşam döngüsü belgesine](lifecycle-and-errors.md)
bakın.
