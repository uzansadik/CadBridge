---
lang: tr
---

# CadBridge.Catia Belgeleri

Bu klasör, CadBridge.Catia kütüphanesinin ne yaptığını, nasıl çalıştığını
ve hangi ölçümlere dayandığını anlatan belgeleri içerir. Belgeler birbirine
bağlıdır; sırayla okumak en iyi yol.

**English version:** [English documentation](../index.md)

> **Bu belgelerdeki ölçümler** gerçek bir CATIA V5 B32 oturumunda alınmıştır.
> Yalnızca sayı, düğüm sayısı ve süre gibi yapısal bilgiler içerir. Hiçbir
> müşteri dosyası, parça adı veya dosya yolu bulunmaz.

## CadBridge.Catia nedir

CATIA V5'i .NET uygulamalarından otomatikleştirmek için yazılmış, bağımlılığı
olmayan bir C# kütüphanesidir. Resmi .NET interop assembly'i yoktur,
`dynamic` kullanılmaz, tip kitaplığından kod üretilmez. COM sözleşmeleri elle
yazılmıştır ve tip güvenli bir public API ile sunulur.

Kütüphane iki temel sorunu çözer:

1. **CATIA'nın COM dünyasını yönetilebilir bir dünyaya taşımak.** Oturum
   yaşam döngüsü, thread sahipliği ve hata anlamlandırma kuralı kütüphanenin
   içinde tanımlıdır; tüketici bunu tekrar yazmaz.
2. **Canlı COM nesnelerini taşımak istememek.** Ürün ağacı okuması yönetilen
   bir anlık görüntüye dönüştürülür. Anlık görüntü COM referansı taşımaz,
   oturum kapandıktan sonra da okunabilir ve herhangi bir thread'den
   kullanılabilir.

## Belgeler

| Belge | İçerik |
|---|---|
| [Genel bakış](overview.md) | Kütüphanenin amacı, katmanları ve tasarım kararları |
| [COM katmanı](com-interop.md) | Tip kitaplıkları, DISPID'ler, apartment kuralları, oturum yaşam döngüsü |
| [Ürün ağacı ve BOM](product-tree-and-bom.md) | Anlık görüntü modeli, referans/instance ayrımı, gruplama kuralı |
| [Ölçüm ve performans](measurement-and-performance.md) | Ölçüm aracı, profil sonuçları, optimizasyon kanıtları |
| [Yaşam döngüsü ve hatalar](lifecycle-and-errors.md) | Dispose kuralları, hata senaryoları, HRESULT sözleşmesi |
| [Kullanım rehberi](usage-guide.md) | Hızlı başlangıç, thread kuralları, API özeti, ölçüm aracı |
| [Kullanım örnekleri](examples.md) | Çalıştırılabilir örnekler ve her birinin gerçek çıktısı |
| [Test stratejisi](testing.md) | Birim ve entegrasyon testleri, izole hata canlandırma |

## Proje durumu ve yol haritası

Bu iki belge geliştirme sürecinin iç notlarıdır ve geliştirme ilerlemesini
tutarlar. Depoda kalırlar, yayınlanan sitenin parçası değildirler:

- [Proje durumu](https://github.com/uzansadik/CadBridge/blob/main/docs/PROJECT_STATE.md)
- [Yol haritası](https://github.com/uzansadik/CadBridge/blob/main/docs/ROADMAP.md)

## Kod nerede

| Yol | İçerik |
|---|---|
| `src/CadBridge.Catia` | Kütüphane. `Interop/Interfaces` altında elle yazılmış COM sözleşmeleri, `Interop` altında oturum ve referans yönetimi, `Documents` ve `Products` altında public sarmalayıcılar |
| `samples/CadBridge.Catia.ConsoleSample` | Örnek program ve ölçüm aracı. `Benchmark` altında ölçüm, `Diagnostics` altında tip kitaplığı okuyucu |
| `tests/CadBridge.Catia.UnitTests` | CATIA gerektirmeyen testler |
| `tests/CadBridge.Catia.IntegrationTests` | Canlı CATIA oturumuna karşı çalışan testler |
| `artifacts/benchmarks` | Ölçüm raporlarının JSON ve CSV çıktıları |

## Hızlı bakış

| Konu | Değer |
|---|---|
| Hedef çalışma zamanı | .NET 10, `net10.0-windows` |
| Kütüphane | `CadBridge.Catia`, sürüm `0.1.0-alpha.1` |
| Harici bağımlılık | Yok |
| Lisans | MIT |
| Ölçülen ağaç okuma süresi | 1454 düğümlük bir montajda medyan 12,7 s ile 17,0 s arasında |
| Sürenin dağılımı | %99,97'si CATIA'nın IDispatch işlemlerinde |
| Birim testi | 65 |
| Entegrasyon testi | 41 |
