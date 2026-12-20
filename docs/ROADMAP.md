# CadBridge.Catia geliştirme planı

Öncelikler, son başarılı oturum testinden sonraki önerilen çalışma sırasıdır. Tamamlandı işareti için ilgili davranışın test kanıtını kaydet.

## 1. İlk görev — Product Tree performansı ve bellek

- [x] Kaynak ağacını, hedef framework’ü, mevcut ConsoleSample ve test projelerini kontrol et. Mevcut davranışı değiştirmeden Release derlemesini doğrula.
- [x] ConsoleSample’a isteğe bağlı `--benchmark` modu ekle. Normal çalışmayı koru. Açık bir CATProduct üzerinde STA thread’de yalnızca okuma yap. Aktif belge uygun değilse kısa açıklamayla çık.
- [x] Bir ısınma, ardından varsayılan 10 ölçüm yap. Tekrar sayısını parametreyle değiştirilebilir tut. Süreyi yalnızca GetTree çevresinde Stopwatch ile ölç. JSON, konsol ve dosya I/O sürelerini karıştırma.
- [x] Ağaçtan toplam düğüm, yaprak, en büyük derinlik ve sıra/hiyerarşiyi içeren kararlı özet hesapla. Root sayımına dahil olsun. Aynı montajın tekrarlı ölçümlerinde sonuçlar eşleşsin. Fark varsa hız karşılaştırmasını geçersiz say.
- [x] Senkron STA çağrısında GC.GetAllocatedBytesForCurrentThread farkını al. GC.GetTotalMemory(false), GC.CollectionCount ve istemci process private bytes değerlerini ayrı kaydet. CATIA process belleğini ölçtüysen ayrı sütun kullan. Her ölçümde hangi process’i izlediğini yaz.
- [x] İki senaryoyu ayrı raporla. A senaryosunda bir bağlantıyla art arda GetTree çalıştır. B senaryosunda her tur Connect, GetTree ve Dispose yap. B için bağlantı dahil toplam süreyi ayrıca yaz. CATIA’yı kapatma.
- [x] Önceki ağaçları listede tutma. Her turdan yalnızca sayısal özeti döndür. Normal ölçümde zorla GC çalıştırma. İlk tur artışını tek başına sızıntı kabul etme.
- [x] Sonuçları `artifacts/benchmarks/` altında müşteri verisi içermeyen CSV veya JSON olarak kaydet. Commit, SDK, runtime, CATIA sürümü, işlem mimarisi, tur sayısı ve medyan/min/maks süreleri raporla.
- [x] Lifecycle öncesi commit varsa ayrı çalışma dizininde aynı koşullarda karşılaştır. Yoksa mevcut sürümü başlangıç ölçümü olarak kaydet. A ve B karşılaştırması geçmiş sürüm karşılaştırması sayılmaz.

**Kabul ölçütü** — İki senaryo aynı tam ağacı üretir, ölçüm sınırları raporda görünür, açık belge değişmez, CATIA çalışır durumda kalır. Gerçek sonuçtan önce performans hedefi veya iyileşme oranı ilan etme.

### 1. adım kanıtı — 19 Aralık 2026

Kaynak: `artifacts/benchmarks/benchmark-2026-12-18T22-19-42Z.*` (1. tur) ve `benchmark-2026-12-18T22-46-55Z.*` (2. tur). SDK 11.0.101, .NET 10.0.16, X64, CATIA V5 B32 (CNEXT.exe). 2. tur commit'i `6083daf`. İzlenen process istemci ve ayrı sütunlarda CNEXT.

- Ağaç: 1454 düğüm, 1251 yaprak, 203 ara düğüm, en büyük derinlik 5, en geniş dal 77 çocuk, 338 farklı parça numarası.
- İmza: 20 turun tamamı `172F71CA…C25D3`. A ve B aynı ağacı üretti, karşılaştırma geçerli.
- Senaryo A GetTree medyan 12684 ms, min 11834 ms, maks 18984 ms.
- Senaryo B GetTree medyan 12988 ms, bağlantı medyan 0,52 ms, tur süresi medyan 13004 ms.
- İkinci tur: senaryo A medyan 14935 ms (min 11084, maks 27530), senaryo B medyan 18353 ms, bağlantı medyan 0,54 ms. Aynı montajda süre 11,1 s ile 27,5 s arasında değişti, varyans CATIA'nın kendi iş yükünden geliyor.
- `GetTree` başına ayrılan yönetilen bellek: medyan 2,33 MB (A), 2,59 MB (B).
- Yönetilen yığın 2,0–13,8 MB, istemci özel baytları 39,5–70,2 MB arasında salındı. Tur tur artan bir yük yok.
- CATIA çalışmaya devam etti (PID değişmedi). Belgeye yazma veya kapatma çağrısı yapılmadı.

Beklenmedik bulgu: `GetTree` düğüm başına yaklaşık 8,7 ms sürüyor. Yönetilen ayırma maliyeti bu sürenin küçük bir kısmı. Bu bir varsayımdır, ölçülmüş değildir.

İkinci tur bu varsayımı ölçtü: COM çağrı profili, sürenin %99,97'sinin COM çağrılarında olduğunu ve yönetilen ağaç kurulumunun 4,4 ms'de kaldığını gösterdi. Ölçüm `artifacts/benchmarks/benchmark-2026-12-18T22-46-55Z.json` içindeki `profile` bölümünde.

### 1. adım kalan işler — tamamlandı

- [x] `GetTree` süresinin kaynağını ölç. Aynı ağacı üreten gezginle her COM çağrısı ayrı ölçüldü. Sürenin %99,97'si COM çağrılarında, yönetilen ağaç kurulumu 4,4 ms. `Products` %46,39, `Item` %15,08, `ReferenceProduct` %11,15, `Name` %10,95, `PartNumber` %8,84, `Count` %7,59. Toplam 8722 çağrı.
- [x] `ComSession.Track` ve `WeakReference` birikiminin ayrılan baytlar ile yönetilen yığın üzerindeki etkisini ölç. Her `GetTree` tam olarak 8722 referans izlemeye alıyor, bu COM çağrısı sayısıyla aynı. Senaryo A'da oturum listesi 10218 ile 61060 arasında büyüyor ve sıkıştırma ile temizleniyor. Senaryo B'de birikim yok, sayaç 8728'de sabit. Birikim oturum yaşam süresine bağlı bir maliyet.
- [x] Çalışma ağacını git deposuna al. Sürüm karşılaştırması için commit kimliği olmadan başlangıç ölçümü hash ile bağlanamıyor. Depo `https://github.com/uzansadik/CadBridge` adresine public olarak push edildi, MIT lisansı eklendi, başlangıç commit'i `3a1b0f4`.
- [x] Ölçümü CATProduct olmayan belge ile dene. Açık bir CATPart üzerinde koruma yolu doğru şekilde reddetti ve mesajda türü yazdı. `IsProductDocument()` bu belgede doğru şekilde False döndü. SDK'ya `DocumentType` ve `IsAssemblyDocument()` eklendi.
- [x] CATIA process belleğini ayrı sütunda ölçmeye karar ver. Ölçülüyor. Process adı tahmin edilmiyor, canlı oturumun yürütülebilir yolundan türetiliyor. İzlenen process her raporda açıkça yazılıyor.

### 1. adımda kalan tek doğrulama — tamamlandı

- [x] Aktif belgenin CATPart olması hâlinde ölçümün çıkış koduyla durması uçtan uca denendi. 19 Aralık 2026 02:04'te CATIA'da aktif belge bir CATPart (`CATPart`) yapıldı. `--benchmark` komutu "The active document is not a CATProduct (type 'CATPart')" mesajıyla çıkış kodu 3 verdi. Hiçbir rapor yazılmadı, hiçbir belge değişmedi. Bu deneme sırasında senaryo B'nin korumayı atladığı ve ham `InvalidOperationException` verdiği görüldü; senaryo B de aynı koruma yoluna bağlandı.

1. adımda açık iş kalmadı. Sıradaki adım 2. adımdır.

## 2. Yaşam döngüsü ve regresyon testleri

- [x] CATIA gerektirmeyen testlerde çift Dispose, yanlış thread, dispose sonrası erişim ve snapshot’ın COM’dan bağımsızlığını kontrol et. STA gerektiren testleri ayrı STA thread’inde çalıştır. `CatiaLifecycleTests` içinde 9 test var. Yönetilen sahte COM nesnesi kullanıldığı için CATIA gerekmiyor. Çift Dispose sorunsuz, dispose sonrası erişim ObjectDisposedException, başka thread erişimi InvalidOperationException. Snapshot oturum bittikten sonra okunabiliyor ve alanları COM tipi taşımıyor. STA testleri `StaTestRunner` ile ayrı thread'de çalışıyor.
- [x] Windows entegrasyon testlerinde iki ayrı Connect aç. Birini dispose ettikten sonra diğerinin kullanılabilir kaldığını doğrula. Eski Document, Product ve koleksiyon erişimlerini de kontrol et. `CatiaSessionIntegrationTests` içinde 5 test var, 19 Aralık 2026'da canlı CATIA B32 oturumuna karşı 5/5 geçti (18 s). Bir session dispose edildiğinde diğeri çalışmaya devam ediyor, eski Document, Product ve koleksiyon erişimleri ObjectDisposedException ile reddediliyor, snapshot oturum sonrası okunabiliyor.
- [x] Aktif belge yokken davranışı, kapatılmış belgeyi ve bağlantı kopmasını test et. Kesintiyi kullanıcı oturumunu sonlandırmadan izole test ortamında canlandır. HRESULT ve InnerException korunmalı. `ComFailureScenarioTests` içinde 7 test var. Kesinti, `Fakes/` altındaki yönetilen sahte COM nesnesiyle canlandırıldı, kullanıcı oturumuna hiç dokunulmadı. Aktif belge yokken davranışı düzeltildi: `ActiveDocument` artık `ArgumentNullException` yerine "There is no active CATIA document." mesajlı `InvalidOperationException` veriyor. Kapatılmış belgede `RPC_E_DISCONNECTED` (0x80010108) korunuyor. Bağlantı kopmasında HRESULT ve asıl exception korunuyor. Bir nesnenin başarısız olması oturumun geri kalanını bozmuyor ve oturum yine dispose edilebiliyor. Ek olarak gerçek CATIA'dan gelen COM hatasının HRESULT'i korunduğu entegrasyon testinde doğrulandı.
- [x] Ölçüme göre Session.Track, WeakReference birikimi, yinelenen QueryInterface ve Count çağrılarını incele. Bir seferde tek optimizasyon uygula, ağacın sırasını ve instance tekrarlarını koru. `77d09b8` commit'i: her wrapper aynı COM nesnesini iki kez izliyordu, bir kez genel AnyObject görünümü olarak bir kez kendi arayüzü olarak. Referans artık nesneyi bir kez tutuyor, türetilmiş sınıflar kendi arayüzlerine izlenen değerin cast'iyle ulaşıyor. Her izlenen referans bir ComReference, bir WeakReference ve bir GC handle maliyetinde olduğu için tur başına izlenen referans 8722'den 4361'e indi, yani yarıya ve GC handle sayısı da yarıya düştü. Ayrılan yönetilen bellek senaryo A'da 2.362.056 B'den 2.172.632 B'ye (%8,0), senaryo B'de 2.586.968 B'den 2.270.136 B'ye (%12,2) indi. Ağaç imzası birebir aynı kaldı, COM çağrı sayısı 8722 olarak değişmedi. Duvar saat süresi değişimi gürültü sınırında, çünkü aynı montajda tur süresi 11,5 s ile 30,2 s arasında salınıyor; kazanç tahmin edilemez.
- [x] Bağımsız STA dispatcher ihtiyacını değerlendir. Gerekirse message pump, çağrı sıralaması, iptal ve kapanış davranışını tasarla. Public async çağrılardan canlı COM wrapper döndürme. Karar: **A seçeneği**, yani mevcut senkron sözleşme korunuyor, SDK dispatcher sağlamıyor. Gerekçe ve yeniden değerlendirme koşulu aşağıda.

### Dispatcher değerlendirmesi — 19 Aralık 2026

Sorun: `CatiaApplication.Connect()` bir STA thread gerektiriyor, thread pool thread'leri MTA'dir. `await Task.Run(() => CatiaApplication.Connect())` "CATIA sessions must be created on an STA thread." hatası veriyor (`Connect_OnAnMtaThread_ExplainsTheApartmentRequirement` testi bunu sabitliyor). Yani mevcut SDK modern async akışta doğrudan kullanılamıyor.

Ölçümden çıkan tasarım kısıtları:

| Kısıt | Değer |
|---|---|
| COM çağrı süresi | Tek çağrı 0,23 ms ile 1,56 ms, toplam ağaç okuması 12–20 s |
| Uçuşta olan çağrı | Güvenli biçimde iptal edilemez, COM çağrısı bitene kadar beklenir |
| Eşzamanlılık | COM apartment kuralı aynı oturuma eşzamanlı çağrıyı yasaklar, dispatcher tek iş parçacıklı olmalı |
| Bağlantı maliyeti | Connect medyan 0,52 ms, yeniden bağlanmak ucuz |
| Message pump | **Gerekmiyor.** Mevcut kod pumpsuz bir STA thread kullanıyor ve tur başına 8722 COM çağrısını sorunsuz yapıyor |
| Sıralama | Tek kuyruk FIFO ile korunur, komut sırası değişmez |
| Canlı wrapper | Public async çağrı canlı COM wrapper döndürmemeli, çalışma anında tip denetimiyle zorlanabilir |

Seçenekler:

| Seçenek | Ne sağlar | Bedeli |
|---|---|---|
| A. Değişiklik yok | Mevcut sözleşme, tüketiciler kendi STA thread'ini kurar | Async tüketiciler için kullanılamaz |
| B. Tek seferlik async çalıştırıcı | `CatiaSta.RunAsync(op, ct)` her çağrıda bir STA thread açar, işi çalıştırıp sonucu döndürür | Uzun ömürlü oturum yeniden kullanılamaz |
| C. Yaşayan oturumlu dispatcher | `CatiaStaSession.ConnectAsync(ct)` ve `RunAsync(op, ct)`, tek STA thread, oturum thread'e bağlı | Kapatma ve iptal semantiği gerekiyor |
| D. Dış dispatcher kütüphanesi | Chisel veya benzeri hazır çözüm | Yeni paket bağımlılığı, net10.0 uyumu belirsiz |
| E. Her method için async karşılık | İdantik async API | API yüzeyi ikiye katlanıyor, canlı wrapper kuralıyla çelişiyor |

Karar: **A.** Ölçüm async'nin asıl kazancının çağrıyı beklemekten çok thread'i bloklamamak olduğunu gösteriyor: Connect 0,52 ms, ağaç okuması 12–20 s. Bir dispatcher bu maliyeti ortadan kaldırmıyor, yalnızca taşıma katmanı ekliyor. B ve C'nin getireceği iptal ve kapanış kuralları ise COM çağrısı bitene kadar beklenemediği için yarı çalışır durumda kalıyor. SDK'nın genel amaçlı bir kütüphane olarak kalması ve tüketicinin kendi STA thread'ini kurması tercih edildi.

Bu karar A seçeneğinin sınırlarını da belirler: SDK async API sağlamaz, dolayısıyla public async çağrıdan canlı COM wrapper dönme riski de ortaya çıkmaz.

Yeniden değerlendirme koşulu: bir tüketicinin web servis veya worker servisi bağlamında SDK'yı kullanması gerekirse ve kendi STA thread'ini kurmak istemiyorsa, o zaman B veya C uygulanmalıdır. O zamana kadar taşıma katmanı eklenmeyecektir.

Tüketiciler için önerilen desen, README'de gösterilmiştir: işi kendi STA thread'inde çalıştırıp yönetilen snapshot'ı thread dışında okumak.

## 3. Document ve Product API kapsamı

- [x] Geçici kopyalarla Open, Add, Read, NewFrom, SaveAs, Close ve STEP export dene. Dosya oluşumunu ve yeniden açılabilirliğini kontrol et. Mevcut dosyaların üzerine yazma.
 `CatiaDocumentLifecycleTests` içinde iki test var, 19 Aralık 2026'da canlı CATIA B32'ye karşı 2/2 geçti. `Add("Product")` → `SaveAs` → `Open` → `Read` → `NewFrom` → `SaveAs` → kopyayı yeniden açma zinciri çalışıyor, dosyalar oluşuyor ve yeniden açılabiliyor. Dışa aktarım da geçti: **CATIA V5 B32 `ExportData` için "stp" formatını kabul ediyor, "STEP" formatını reddediyor.** Format dizesi dosya uzantısından bağımsız. Test kendi oluşturduğu boş ürünü 2066 baytlık bir STEP dosyasına aktarabildi, yani geometri zorunlu değil. Test ortasında başarısız olsa bile belgeler kapatılıyor, açık belge sayısı 249'dan 249'a dönüyor. Mevcut hiçbir dosyaya yazılmadı, bütün dosyalar tek geçici dizinde oluşup silindi.
- [x] BSTR setter’ları, Product metadata ve referans/instance davranışını doğrula. Product ekleme, kaldırma ve değiştirme testlerini boş deneme montajında yap.
 `CatiaProductAssemblyTests` içinde 6 test var, 19 Aralık 2026'da canlı CATIA B32'ye karşı geçti. Setter DISPID'leri tahmin edilmedi, CATIA V5 B32 tip kitaplığından okundu: örnekteki `--type-lib` aracı `PSTypeLib.tlb` ve `InfTypeLib.tlb` dosyalarından arayüz üyelerini DISPID ve invoke türüyle döküyor. `Product` için PartNumber (0x6005000B), Revision (0x6005000D), Definition (0x6005000F), Nomenclature (0x60050011), DescriptionRef (0x60050015) ve DescriptionInst (0x60050017) put içeriyor, taban nesnede de Name (0x60040002) put içeriyor. Metadata yazma ve geri okuma çalışıyor, instance adı değiştirilebiliyor, bileşen eklenip kaldırılabiliyor.
 İki CATIA davranışı ölçülüp teste bağlandı: **bir belge içinde parça numarası benzersizdir**, `AddNewProduct` numarayı otomatik benzersizleştiriyor ve alınmış bir numarayı yazmak sessizce yok sayılıyor. **Instance açıklaması yalnızca bileşende vardır**, kök üründe `DescriptionInst` boş kalıyor.
- [x] Arama ve BOM için tekrar eden referanslar, farklı revizyonlar, aynı isimli alt montajlar ve yüklenmemiş bileşenlerle testler hazırla. Kullanım adedi ile benzersiz referans sayısını ayır. Gruplama kuralını açıkça belgele.
 Revision okumanın maliyeti ölçüldü: ağaç başına 1454 ek COM çağrısı, 1200 ms COM süresi (çağrı süresinin %7,32'si) ve 179 200 bayt ek ayrılan bellek (%8,3). Bu yüzden `GetTree(bool includeRevision)` aşırı yüklemesi eklendi; `includeRevision: false` revizyonu okumuyor, ağaç okuması %7 hızlanıyor ama BOM aynı parça numarasının farklı revizyonlarını ayıramıyor.
 **Kapsam dışı kalan:** yüklenmemiş bileşen (çözümlenemeyen referans) senaryosu kurulamadı, çünkü çözümlenemeyen bir referans CATIA dışından üretilmeli. Gruplama kuralı boş ya da çözümlenemeyen bir referansı ayrı satır olarak ele alır, ama bu senaryo testle doğrulanmadı.

## 4. Yeni COM modülleri

- [x] Önce MecModTypeLib.tlb içindeki PartDocument, Part, Bodies ve Body IDL’lerini doğrula. AsPartDocument ve gövde listeleme ile başla.
 `MecModTypeLib.tlb` içindeki dört arayüzün IID’leri ve DISPID’leri kendi tip kitaplığı okuyucumuzla okundu, tahmin edilmedi: `PartDocument` (818C8B33-806B-0000-0280-030D3B000000, Part 0x60060000, Product 0x60060001), `Part` (D402D912-39A4-11D1-A26C-0000F87546FD, Bodies 0x60050004, MainBody 0x60050000, Update 0x60050017), `Bodies` (EB50B19A-3B2D-11D1-A26C-0000F87546FD, Count 0x60040004, Item 0x60050001, Add 0x60050000) ve `Body` (F5303B8F-39AD-11D1-A26C-0000F87546FD, Name 0x60040002). SDK’ya `Document.AsPartDocument()`, `PartDocument.Part`, `PartDocument.Product`, `Part.Bodies`, `Part.MainBody`, `Part.Update`, `BodyCollection.Item(int)`, `BodyCollection.Add()` ve `Body` eklendi. `CatiaPartModuleTests` içinde 3 test var, 19 Aralık 2026'da canlı CATIA B32'ye karşı 3/3 geçti: bir açık CATPart'ta gövde listelendi, parça belgesinin Product'i okundu ve bir montajda `AsPartDocument()` doğru şekilde reddedildi. `Bodies.Item` için VARIANT indeks kullanımı tahminle değil gerçek sunucuda doğrulandı.
- [x] Parça modülünü tamamla: `Body.Shapes`, `Part.GeometricElements`, `Part.HybridBodies`, `Part.AxisSystems` ve `Part.FindObjectByName` sözleşmeleri.
 `Body.Shapes`, `Part.GeometricElements`, `Part.HybridBodies`, `Part.AxisSystems` ve `Part.FindObjectByName` sözleşmeleri eklendi. `Shape`, `ShapeCollection`, `GeometricElement`, `GeometricElementCollection`, `HybridBody`, `HybridBodyCollection`, `AxisSystem` ve `AxisSystemCollection` sarmalayıcıları yazıldı. Arayüzlerin IID ve DISPID’leri yine kendi tip kitaplığı okuyucumuzla okundu: `Shape` (2F7D87A9-3FF6-11D1-A26C-0000F87546FD), `Shapes` (4865577D-3FF7-11D1-A26C-0000F87546FD), `GeometricElement` (9BABE7DE-6A87-11D1-A280-0000F87546FD), `GeometricElements` (6ECEC8A4-6A86-11D1-A280-0000F87546FD), `HybridBody` (49EC1846-E827-11D2-9265-006094B9A462), `HybridBodies` (E567225A-E83D-11D2-9265-006094B9A462), `AxisSystem` (6E1073C2-D7CB-11D3-85A0-00108301432B), `AxisSystems` (DBC3C6D0-D7CB-11D3-85A0-00108301432B). `CatiaPartModuleTests` 5 teste çıkarıldı, 19 Aralık 2026’da canlı CATIA B32’ye karşı 5/5 geçti: bir açık CATPart’ta 1 gövde, 1 eksen sistemi (Absolute Axis System, current True), 1 hybrid gövde, gövdenin 1 şekli okundu ve `FindObjectByName` bir gövde adını buldu. `AxisSystem.IsCurrent` için VARIANT_BOOL marshalling’i gerçek sunucuda doğrulandı.
- [x] HybridBody, Parameters, Relations, Selection ve Search desteğini ekle.
 `Part.Parameters`, `Part.Relations`, `HybridBody.HybridShapes` ve `Document.Selection` eklendi. `Parameters`, `Relations` ve `ParameterSet` arayüzleri KweTypeLib.tlb içinde, `Selection` ve `SelectedElement` InfTypeLib.tlb içinde, `HybridShapes` ve `HybridShape` ise MecModTypeLib.tlb içinde bulundu; hepsinin IID ve DISPID değerleri kendi tip kitaplığı okuyucumuzla okundu. `Parameter`, `ParameterCollection`, `ParameterSet`, `Relation`, `RelationCollection`, `HybridShape`, `HybridShapeCollection`, `Selection` ve `SelectedElement` sarmalayıcıları yazıldı. `CatiaPartModuleTests` 8 teste çıkarıldı, 19 Aralık 2026’da canlı CATIA B32’ye karşı 8/8 geçti: bir açık CATPart’ta 18 parametre, değerleri ve salt okunurluk durumlarıyla okundu, ilişki ve seçim koleksiyonları okundu, hybrid gövde ve hybrid şekilleri okundu. `Parameter.ValueAsString` için BSTR dönüş tipi ve `Relation.IsConst`/`Activated` için VARIANT_BOOL marshalling’i gerçek sunucuda doğrulandı.
- [x] Position, dönüşüm matrisleri, Analyze ve ölçümler için birim ve koordinat sistemi testleri yap. SAFEARRAY sınırlarını doğrula.
 Dönüşüm matrisi, Analyze ve SAFEARRAY sınırları kapandı: `Position.GetComponents()` 12 değer döndürdü, kütle/hacim/ıslak alan/ağırlık merkezi/atalet matrisi okundu, atalet dizisi 3×3 yani 9 değerli (3 değer denendiğinde CATIA reddediyor). Birimler fiziksel tutarlılıkla doğrulandı: kütle kg, hacim mm³, ağırlık merkezi mm, atalet kg·mm²; kütle ve hacimden türetilen yoğunluk 999,9999999999867 kg/m³ olarak parçanın bildirdiği 1000 değerine otuz saniyede on dört basamak uyuyor. Atalet matrisi simetrik ve pozitif çıktı, üç eşitlik (Ixy=Iyx, Ixz=Izx, Iyz=Izy) hem birimi hem marshalling'i doğruluyor.
 `Viewer3D` üyeleri ve kamera/bakış noktası zinciri 19 Aralık 2026'da `oleview/IDL/` altındaki tam IDL dökümünden yazıldı ve **20 Aralık 2026'da canlı CATIA B32'de doğrulandı**: 7 kamera, near/far limit, aydınlatma yoğunluğu ve modu, görüntüleme ve gezinme modları, kırpma modu, ışık kaynağı sayısı, bakış noktasının kökeni/yönleri/odak uzaklığı/görüş açısı/izleme biçimi okundu.
 Dönüşüm matrisi eklendi ve doğrulandı: `Product.Position.GetComponents()` 12 değer döndürdü (1,0,0, 0,1,0, 0,0,1, 0,0,0 — birim matrisi). `Product.Move` mevcut. `Position.SetComponents` ve `Move.Apply` yazma yolları olarak eklendi, testte çağrılmadı çünkü montajı taşırlardı.
 Ölçüm modülü eklendi ve doğrulandı: `Product.Analyze` üzerinden kütle 769,78, hacim 769 782 692, ıslak alan 120 272 183 okundu; ağırlık merkezi SAFEARRAY ile 3 değer (3587,60 / 0,90 / 2199,34); atalet matrisi **3×3, yani 9 değer** (1915010987,05 / 53287,70 / 347797209,44 / 53287,70 / 1362266236,40 / 1018667,76 / 347797209,44 / 1018667,76 / 1493405373,91). Atalet dizisi 9 değerlik; 3 değer denendiğinde CATIA "The method GetInertia failed" ile reddediyor. Ölçüler ürünün birim sistemini kullanıyor, ayrı bir birim dönüşümü kütüphanede yok.
- [ ] Geometry, ShapeFactory, görüntüleme ve ekran görüntüsü API’lerini ihtiyaca göre ekle. Her modüle küçük bir örnek ve gerçek CATIA test kaydı ekle.
 Geometri modülü eklendi: `Sketch`/`Sketches`, `Shape`/`Solid`/`ShapeInstance`, `GeometricElement` ve `GeometricType`, `Geometry2D`/`Curve2D`/`Line2D`/`Point2D`/`Circle2D`, `Constraint`/`Constraints` ve enum'ları, `Factory2D`, `AxisSystem` (origin, vektörler, eksenler), `OriginElements`. Görüntüleme ve ekran görüntüsü eklendi: `Application.Windows`/`ActiveWindow`, `Window`, `Viewer`/`Viewer3D`, `ViewerCollection`, `CaptureToFile` ve `CatCaptureFormat` enum'u (CGM, EMF, TIFF, gri TIFF, BMP, JPEG, PDF, SVG). Sözleşmeler CATIA V5 B32 IDL'inden alındı, tahmin edilmedi.
 ShapeFactory de eklendi: `Part.ShapeFactory` üzerinden Pad ve Pocket'un sketch'ten ve referanstan üretilmesi. CATIA'nın shape factory'si 88 üye taşıyor ve her biri kendi tipini döndürüyor (Pad, Pocket, Hole, Revolution, Loft...), bu yüzden kapsam bilinçli olarak dar tutuldu: dört oluşturma yolu eklendi, sonuç `PartDesignFeature` olarak döndürülüyor. Özellik oluşturma yolları testte çağrılmadı, montajı değiştirirlerdi. `ShapeFactory` MecMod'un `Part` arayüzünde (0x60050006), PSTypeLib'in `Product` arayüzünde değil; bu ayrım ilk denemede hata verdi ve düzeltildi.
 Üç boyutlu görüntüleme ve kamera zinciri 19 Aralık 2026'da eklendi: `Viewer3D` (Viewpoint3D, Translate, Rotate, LightSources, LightingIntensity, LightingMode, NavigationStyle, RenderingMode, NearLimit, FarLimit, ClippingMode, Foggy, Ground), `Viewer2D`, `Viewpoint3D`, `Viewpoint2D`, `Camera`, `CameraCollection`, `LightSource`, `LightSourceCollection`, `Viewer.AsViewer3D()`, `Viewer.AsViewer2D()`, `Viewer.NewCamera()` ve `Document.Cameras`. Altı enum (`CameraType`, `ProjectionMode`, `LightingMode`, `NavigationStyle`, `RenderingMode`, `ClippingMode`) IDL'den okundu. Örnek program `--demo-viewing` moduyla çalışıyor. Birim testleri yönetilen sahte COM nesnesiyle 11 yeni test içinde geçti; **20 Aralık 2026'da canlı CATIA B32'de doğrulandı**: 7 kamera, near/far limit, aydınlatma, görüntüleme ve gezinme modları, bakış noktasının kökeni/yönleri/odak uzaklığı/görüş açısı/izleme biçimi okundu.
 Kalan: ShapeFactory'nin **yazma** yolları (`AddNewPad`, `AddNewPocket` ve referanslı hâlleri) hâlâ canlı çağrılmadı. Bunlar modeli değiştirdiği için testte geçici bir kopyada çalıştırılmalı. Kopyalanacak veri `cad/` klasöründeki `Box.CATPart`; pocket için gövdede kullanılmayan ikinci bir profil gerekiyor.
- [x] `PartServices.GetSubElements` ile şekilden yüz, kenar ve köşe topolojisine git.
 Servis nesnesi **elde edildi**: CATIA'nın kendi yardım dosyası (`V5Automation.chm`) `myPart.GetItem("CATPartServices")` yolunu veriyor. Ad `"PartServices"` değil, `"CATPartServices"`. Boyut sırası da tersi varsayılmış: 0=köşe, 1=kenar, 2=yüz; SDK'ya `SubElementDimension` enum'u eklendi.
 20 Aralık 2026'da canlı CATIA B32'de üç hazırlanmış parça üzerinde doğrulandı: `Box.CATPart` üzerinde **8 köşe, 12 kenar, 6 yüz** — kutu geometrisiyle birebir. `Cylinder.CATPart` üzerinde 0 köşe, 2 kenar, 3 yüz; `duplicates: true` ile 4 kenar ve 4 yüz. Etiketler GenericNaming biçiminde: "Vertex of Pad.1", "Edge of Pad.1", "Face of Pad.1"; `Reference.Name` ise kısa "Face".
 İki marshalling kısıtı bulundu ve düzeltildi: dönüş tipi arayüz olamaz (.NET'in COM bağlayıcısı dönen nesneyi arayüze çeviremiyor, `DISP_E_PARAMNOTFOUND` veriyor) ve dönen koleksiyon `References` arayüzünü uygulamadığı için `Item` üyesi `Interop/LateBound.cs` yardımcısıyla adıyla çağrılıyor.
 `Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`, `RectilinearEdge`, `Vertex`, `ShapeCollection.GetBoundary(label)`, `SketchCollection.GetBoundary(label)` ve `HybridShapeCollection.GetBoundary(label)` eklendi. `Part.CreateReferenceFromName`, `CreateReferenceFromGeometry`, `CreateReferenceFromObject`, `CreateReferenceFromBRepName` ve `Part.GetCustomerFactory` de eklendi.
 **Sınırın geometrisi okunamıyor.** `GetSubElements` referansları sayıyor ve adlandırıyor ama topoloji nesnesi değil: `Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge` ve `Vertex` arayüzlerinin hiçbiri QI edilmiyor. `GetBoundary` ölçülen 20'den fazla etikette E_FAIL veriyor — basit adlar, GenericNaming etiketleri, sketch eleman adları ve normalize edilmiş BRep adı dahil. `CreateReferenceFromName` de GenericNaming etiketini kabul etmiyor.
 **BRep adıyla referans almak çalışıyor.** CATIA'nın kendi makrolarından (`V5Automation.chm` → `online/CAAScdPriUseCases/macros/`) kenar (`REdge:(Edge:(...))`) ve yüz (`FSur:(Face:(Brp:(Pad.1;2);None:();Cf9:()));...)`) ad biçimleri bulundu; `Part.CreateReferenceFromBRepName` her ikisini de kabul ediyor ve **normalize edilmiş** adı döndürüyor (`None:()` → `None:();Cf8:()`, sona `;MFBRepVersion_CXR3_SP2`). Referansın `Name` değeri CATIA'nın otomatik adı ("CATIAReference16").
 Sarmalayıcılar (`Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`, `RectilinearEdge`, `Vertex`) hazır; bir etiket biçimi bulunduğunda devreye girecekler. BRep adıyla referans almak, ShapeFactory'nin yazma yollarını da açıyor: fillet ve pocket gibi özellikler bir `Reference` bekliyor.

- [x] Windows CI’da derleme, bağımsız testler ve pack çalıştır. Lisanslı CATIA gerektiren entegrasyon testlerini ayrı tut.
 `.github/workflows/ci.yml` eklendi. `build` işi her push ve pull request’te Windows üzerinde geri yükleme, derleme, birim testleri ve paket üretimini çalıştırır, paketi ve test sonuçlarını artefakt olarak yükler. `integration` işi yalnızca `workflow_dispatch` ile elle tetiklenir, lisanslı CATIA gerektirdiği için çekme isteği işinde koşmaz ve başarısız olsa da işi durdurmaz.
- [x] Temiz bir tüketici projesinde yerel paketi kur. XML dokümantasyonu, README, simgeler, bağımlılıklar ve paket içeriğini doğrula.
 Temiz bir tüketici projesi yerel feed üzerinden `CadBridge.Catia` 0.1.0-alpha.1 paketini kurdu, public API’ye karşı derlendi ve koştu. Yönetilen taraf doğrulandı: ağaç özeti ve BOM gruplaması paketten gelen tiplerle çalışıyor. Paket içeriği: DLL, XML dokümantasyonu, README, sıfır bağımlılık. Simge yok, galeri varsayılanı gösteriyor.
- [x] Paket kimliği, sürüm, depo adresi, kod lisansı ve kullanılan CATIA sözleşmesinin üçüncü taraf geliştirme/dağıtım kapsamını doğrula. Açık kaynak lisansı veya dağıtım yetkisi varsayma.
 Paket kimliği `CadBridge.Catia`, sürüm `0.1.0-alpha.1`, depo adresi `https://github.com/uzansadik/CadBridge`, lisans MIT ifadesi olarak doğrulandı ve açıklama ile sürüm notları zenginleştirildi. Üçüncü taraf kapsamı incelendi: kütüphane CATIA’nın COM arayüzlerini elle yazılmış sözleşmeler olarak içerir, paket Dassault’a ait ikili, tip kitaplığı veya dokümantasyon **içermez**; MIT lisansı yalnızca kütüphanenin kendi kodunu kapsar ve CATIA lisansı gerekir. **Elle yazılmış arayüz bildirimlerinin dağıtımının kullanıcının Dassault lisans sözleşmesiyle uyumlu olduğu kullanıcı tarafından doğrulanmalıdır.** Bu hukuki bir sorudur ve teknik olarak varsayılmadı.
- [ ] Kullanıcının açık yayın talimatıyla NuGet.org ön sürümünü yayımla. Desteklenen sürümleri gerçek test sonuçlarına göre belirt.

## Bir sonraki agent için ilk görev metni

> CadBridge’in mevcut kaynaklarını incele. Yol haritasının 1. ve 2. adımları, 3. adımın üç maddesi ve 4. adımın paketleme maddeleri tamamlandı. 4. adımda üç boyutlu görüntüleme ve `PartServices` topolojisi kod olarak yazıldı; eksik olan canlı CATIA doğrulaması.
 Kullanıcı entegrasyon testlerinin test koşucusu içinde döngüye girmesini istemiyor: **canlı doğrulama kullanıcının elle çalıştırmasıyla yapılacak.** Örnek programın `--demo-topology` ve `--demo-viewing` modları bunun için var; kullanıcı çıktıyı yapıştırıyor.
 Birim testleri CATIA gerektirmez ve her zaman çalıştırılabilir: `dotnet test tests/CadBridge.Catia.UnitTests -c Release`.
 Sözleşme yazarken iki kaynak var: `oleview/IDL/` altındaki tam IDL dökümleri ve CATIA kurulumundaki `V5Automation.chm` (yardım dosyası; `hh.exe -decompile` ile geçici klasöre açılır). Yardım dosyası üyelerin **çalışma zamanı örneklerini** veriyor ve birçok hatayı çözdü. Ölçmediğin sonuçları raporlama, proje durumunu güncelle.
