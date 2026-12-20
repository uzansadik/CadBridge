---
lang: tr
---

# Yaşam döngüsü ve hatalar

## Yaşam döngüsü kuralları

Kütüphane dört kural uygular. Bu kurallara uyan bir tüketici, COM yaşam
döngüsüyle bir daha uğraşmaz.

| Kural | Neden |
|---|---|
| Oturumu bir STA thread'de oluştur | CATIA tek iş parçacıklı bir apartment'ta çalışır |
| Oturumu yalnızca onu oluşturan thread'de kullan | COM apartment'ları yeniden girişe izin vermez |
| Canlı wrapper'ları bu thread'in dışına taşıma | Anlık görüntü tam olarak bunun için var |
| İş bitince oturumu dispose et | Oturumun oluşturduğu COM referanslarını bırakır |

### Dispose ne yapar

Oturumda `Dispose` çağrısı:

- bütün izlenen referansları temizler ve COM referanslarını bırakır,
- o oturumdan oluşturulan bütün wrapper'ları geçersiz kılar,
- sonraki her erişimi `ObjectDisposedException` ile reddeder.

### Dispose ne yapmaz

`Dispose`:

- **CATIA'yı kapatmaz**,
- **açık belgeleri kapatmaz**,
- pencereyi veya workbench'i kapatmaz,
- açık olan belgeyi değiştirmez.

CATIA'nın kapanmasını isteyen tüketici açıkça `Quit()` çağırır:

```csharp
using var catia = CatiaApplication.Connect();

// ... iş ...

catia.Quit();   // CATIA'yı kapatır, sonra oturumu dispose eder
```

## Hatalar

### Neler korunur

COM hataları yeniden yazılmaz. HRESULT ve asıl exception çağırana
değişmeden ulaşır:

```csharp
try
{
    var document = application.Documents.Item(999999);
}
catch (COMException ex)
{
    ex.HResult;        // korundu
    ex.InnerException; // korundu
}
```

Hata sarıldığında da aynı geçerlidir: `CatiaConnectionException` asıl
nedeni `InnerException` olarak taşır, böylece HRESULT yine erişilebilir
olur.

### Hata kataloğu

| Durum | Ne olur | Nerede doğrulanıyor |
|---|---|---|
| Aktif belge yok | `InvalidOperationException`: *"There is no active CATIA document."* | Birim ve entegrasyon |
| Belge koleksiyonu yok | `InvalidOperationException`: *"CATIA did not return a document collection."* | Birim |
| Bir tabanlı indeks | `ArgumentOutOfRangeException` | Birim ve entegrasyon |
| Sınırdan büyük indeks | CATIA'nın HRESULT'ıyla `COMException` | Entegrasyon |
| Dispose sonrası erişim | `ObjectDisposedException` | Birim ve entegrasyon |
| Başka thread'den erişim | `InvalidOperationException` | Birim ve entegrasyon |
| Kapatılmış belge | `COMException` ve `RPC_E_DISCONNECTED` (0x80010108) | Birim |
| Bağlantı kopması | `COMException`, HRESULT ve asıl exception korunur | Birim |
| Bir nesne hata verir | Oturumun geri kalanı çalışmaya devam eder | Birim |
| Hata sonrası dispose | Oturum yine düzgün dispose edilir | Birim |

### Eklenmesi değerli iki mesaj

`ActiveDocument` ve `Documents`, CATIA nesne döndürmediğinde
`ArgumentNullException` ile başarısız oluyordu. Bu istisna kullanıcıya ne
olduğunu söylemiyordu. Artık ikisi de durumu kelimelerle bildiriyor:

```
There is no active CATIA document.
CATIA did not return a document collection.
```

### Hata veren bir nesne oturumu bozmaz

Başarısız olan bir COM çağrısı oturumu zehirlemez. Hata veren nesne
hatayı bildirir, oturumun geri kalanı çalışmaya devam eder ve oturum yine
dispose edilebilir. Birim testleri bunu doğrular: bir nesne hata durumuna
alınır, hata o nesnede gözlemlenir ve sonra uygulamanın diğer özellikleri
sorunsuz okunur.

## CATIA oturumu olmadan hataları canlandırmak

Bağlantı kopması, kapatılmış belge veya ölü sunucu durumları, çalışan
CATIA'yı rahatsız etmeden canlandırmak zordur. Bu yüzden kütüphane bunları
COM nesnesi yerine **yönetilen bir sahte nesne** ile canlandırır.

Sahte nesne birim test projesinde durur ve gerçek nesneyle aynı COM
sözleşmesini uygular. Hata durumuna geçirilebilir:

```csharp
document.Fail(new FakeComException(
    "The server is not available.",
    0x80010020,
    cause));
```

Bununla testler şunları doğrular:

- HRESULT korunur,
- asıl exception inner exception olarak korunur,
- oturum kullanılabilir kalır,
- oturum yine düzgün dispose edilir.

Kullanıcı oturumuna hiç dokunulmaz; hata senaryolarının tekrarlanabilir
olmasının sebebi de budur. Gerçek bir sunucu ölümü bilerek **canlandırılmadı**:
bu, CATIA sürecini sonlandırmayı gerektirirdi.

İki davranış canlı CATIA oturumuna karşı ölçüldü ve orada doğrulanıyor:

- **Gerçek bir COM hatası HRESULT'ini korur.** Var olmayan bir belge
  istemek, CATIA'dan gerçek bir hata üretir ve HRESULT'i değişmeden çağırana
  ulaşır.
- **Kapatılmış belge `RPC_E_DISCONNECTED` bildirir.** Belge yaşam döngüsü
  testi bir belgeyi kapatır ve sonra okur.

## Canlı oturumda belge yaşam döngüsü

Yaşam döngüsü testi belge işlemlerini geçici kopyalar üzerinde dener:

```
Add("Product") -> SaveAs -> Close
Open -> Close
Read -> Close
NewFrom -> SaveAs -> Close
Open(copy) -> Close
ExportData -> Close
```

Her şey tek bir benzersiz geçici dizine yazılır ve sonra silinir. Hiçbir
mevcut dosyaya dokunulmaz. Test, açık belge sayısının baştan sona aynı
kaldığını doğrular ve belgelerini `finally` bloğunda kapatır; böylece
başarısız bir koşum da hiçbir şey açık bırakmaz.

### Kolayca yanlış yapılan bir format ayrıntısı

CATIA V5 B32, `ExportData` formatı olarak **`"stp"`** kabul eder ve
**`"STEP"`** değerini *"The method ExportData failed"* ile reddeder. Format
adı dosya uzantısından bağımsızdır. Bu bulgu `ExportData` dokümantasyonuna
yazıldı.

İlk deneme, dışa aktarılan belgenin geometrisi olmadığı için hatanın
kaynaklandığını düşündü. Bu yanlıştı: test, geometrisi hiç olmayan kendi
oluşturduğu bir ürünü başarıyla aktarabildi. Tek sebep format adıydı.
