# CadBridge.Catia geliştirme rehberi

CadBridge.Catia, CATIA V5 Automation için Windows üzerinde çalışan bağımsız bir .NET SDK’sıdır. Kapsamı genel CAD otomasyonuyla sınırla. Şirket, müşteri, ERP, kullanıcı arayüzü veya belirli bir uygulamaya ait iş kurallarını pakete taşıma.

## Oturuma başlarken

1. Önce `docs/PROJECT_STATE.md` ve `docs/ROADMAP.md` dosyalarını oku. COM ve wrapper kodu için `.claude/rules/catia-interop.md` kurallarını uygula.
2. Gerçek kaynak ağacını ve `git status --short` çıktısını incele. Bu belgeler konuşmadan aktarıldı. Kodla çelişki varsa hangi davranışın değiştiğini belirt. Kullanıcının mevcut değişikliklerini koru.
3. Kullanıcı “devam” derse yol haritasındaki ilk açık adıma geç. İlk görev 10 bin satır ölçeğindeki montajda performans ve bellek ölçümü. Önceki başarıları yeniden geliştirme.
4. Türkçe yanıt ver. C# API adları ve public XML açıklamaları İngilizce olsun. Kod aktarırken proje köküne göre dosya yollarını belirt. Depoya yazamıyorsan değişen dosyaları eksiksiz ver. Bir constructor değişince çağıranları ve örnek uygulamayı aynı değişiklikte güncelle.

## Proje sınırları

- Hedef `net10.0-windows`. Yerel geliştirme dizini örneği `C:\Project\CadBridge`. Bu yolu SDK içine gömme.
- Tek paket `src/CadBridge.Catia`. Testler ve `samples/CadBridge.Catia.ConsoleSample` paketlenmez. Mevcut proje dosyalarından framework, sürüm ve paket ayarlarını kontrol et.
- Elle tanımlanmış internal COM sözleşmeleri ve strongly typed public wrapper sınıfları kullan. `dynamic`, harici CATIA Interop assembly’si ve otomatik TLB generator ekleme.
- Dışarıya açık üyelerde XML dokümantasyonu koru. Mevcut imzaları, 1 tabanlı indeksleri ve `Item()` davranışını sessizce değiştirme.
- Yeni paket bağımlılığının nedenini açıkla. Gerçek CAD verilerini, TLB dosyalarını ve müşteri isimlerini örneklere, loglara ya da NuGet paketine ekleme.

## Doğrulama

Proje kökünde, mevcut dosyaları kontrol ettikten sonra uygun komutları çalıştır.

```powershell
dotnet --info
dotnet build src/CadBridge.Catia -c Release
dotnet build samples/CadBridge.Catia.ConsoleSample -c Release
dotnet test tests/CadBridge.Catia.UnitTests -c Release
dotnet pack src/CadBridge.Catia -c Release -o artifacts/packages
```

Test projesi yoksa bunu belirt. Boş test şablonunu işlevsel doğrulama olarak raporlama. CATIA gerektiren testleri yalnızca uygun Windows oturumunda çalıştır. Önce örneğin hangi işlemleri yaptığını kontrol et. Varsayılan testler açık dosyalara yazmasın ve CATIA’yı kapatmasın.

Her değişiklik sonunda gerçekleşen testleri, doğrulanamayanları ve sıradaki adımı bildir. Kalıcı karar ve ölçümleri proje durumuna, tamamlanan işleri yol haritasına işle. Yerel paket üretimi yayımlama izni anlamına gelmez.
