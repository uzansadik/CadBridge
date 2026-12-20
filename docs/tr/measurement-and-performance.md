---
lang: tr
---

# Ölçüm ve performans

## Neden önce ölçmek

Performans iddiaları genellikle yanlış çıkar. "Yavaş" bir işlem, yavaş olan
kısım yönetilen kod olmadığında, yönetilen tarafı optimize etmek hiçbir şey
kazandırmaz.

Bu yüzden kütüphane, ölçüm aracını koddan önce yazdı. Araç, olayların
gerçekten nerede gerçekleştiğini göstermeden hiçbir optimizasyon
yapılmadı.

## Araç

Ölçüm aracı örnek programın `--benchmark` modudur.

```powershell
CadBridge.ConsoleSample.exe --benchmark --profile
```

| Mod | Ne yapar |
|---|---|
| `--benchmark` | Zamanlama ve bellek ölçümü, iki senaryo |
| `--profile` | Her COM çağrısının süresini ayrı ayrı ölçer |
| `--probe-documents` | Aktif belge koruma yollarını sınar |
| `--type-lib` | Bir tip kitaplığının arayüz üyelerini dökér |

Seçenekler: `--iterations`, `--warmup`, `--profile-iterations`, `--output`,
`--scenario`.

### Ölçüm sınırları

Zamanlayıcı **yalnızca** `ProductDocument.GetTree()` çağrısını sarar.
Özet hesabı, konsol yazımı ve dosya yazımı ölçülen bölgenin dışındadır.
Ayrılan bellek, aynı çağrının etrafındaki
`GC.GetAllocatedBytesForCurrentThread()` farkıyla ölçülür.

Bu sınırlar raporun `settings.measuredRegion` ve `settings.allocationRegion`
alanlarında yazılıdır; rapor kendi kendini açıklar.

### Zorla GC çalıştırılmaz

Normal ölçümde `GC.Collect` çağrılmaz. Zorla toplama, ölçülen sistemi
değiştirir ve sonucu gerçekçi olmaktan çıkarır. GC sayaçları (gen 0/1/2)
raporda ayrı sütunlar olarak tutulur, ama müdahale edilmez.

## Senaryolar

| Senaryo | Akış | Ölçtüğü |
|---|---|---|
| **A** | Tek bağlantı, art arda `GetTree` | Tek oturumda tekrarlı okumanın maliyeti |
| **B** | Her tur `Connect` → `GetTree` → `Dispose` | Bağlantı kurma maliyeti ve oturum yaşam döngüsünün etkisi |

Senaryo B ayrıca bağlantı süresini ve turun toplam süresini ayrı raporlar.

Her iki senaryo da aynı ağacı üretmeli ve ürettiği ağacın imzası her turda
aynı olmalıdır. Değilse karşılaştırma geçersiz sayılır ve raporda
"comparison valid: no" olarak yazılır.

## Profil

Profil modu, SDK'nın çıkarıcısıyla **aynı sırada aynı COM çağrılarını**
yapan bir gezgin kullanır. Gezgin ürettiği ağacın imzası `GetTree` imzasıyla
birebir aynıdır; yani profil, ölçülen işin profilidir.

## Sonuçlar

Ölçümler, 1454 düğümlük bir montaj üzerinde alınmıştır. Düğüm sayıları ve
süreler yapısal bilgilerdir; hiçbir müşteri adı veya dosya yolu içermez.

### Ağacın yapısı

| Gösterge | Değer |
|---|---|
| Toplam düğüm (kök dâhil) | 1454 |
| Yaprak | 1251 |
| Ara düğüm | 203 |
| En büyük derinlik | 5 |
| En geniş dal | 77 çocuk |
| Farklı parça numarası | 338 |

### Süre

| Senaryo | Ölçüm | Medyan | min | maks |
|---|---|---|---|---|
| A | Ölçüm 1 | 12684 ms | 11834 ms | 18984 ms |
| A | Ölçüm 2 | 17023 ms | 14292 ms | 27530 ms |
| B | Ölçüm 1 | 12988 ms | 11545 ms | 18565 ms |
| B | Ölçüm 2 | 14892 ms | 13173 ms | 24161 ms |

Bağlantı süresi medyanı **0,52 ms**. Yani bağlantı kurma maliyeti, ağaç
okuma maliyetinin yanında ihmal edilebilir.

> Aynı montajda tur süresi 11,1 s ile 27,5 s arasında salınıyor. Bu
> varyans CATIA'nın kendi iş yükünden geliyor, istemciden değil. Bu yüzden
> tek tur sonucu ölçüm sayılmaz ve bu belgede **hiçbir hız kazancı
> ilan edilmiyor**.

### Nereye gidiyor zaman

| Çağrı | Çağrı sayısı | Süre | Çağrı başına | Pay |
|---|---|---|---|---|
| `Products` | 1454 | 6170 ms | 1,415 ms | **%46,39** |
| `Item` | 1453 | 2005 ms | 0,460 ms | %15,08 |
| `ReferenceProduct` | 1453 | 1483 ms | 0,340 ms | %11,15 |
| `Name` | 1454 | 1457 ms | 0,334 ms | %10,95 |
| `PartNumber` | 1454 | 1175 ms | 0,269 ms | %8,84 |
| `Count` | 1454 | 1010 ms | 0,231 ms | %7,59 |

| Alan | Değer |
|---|---|
| Toplam gezinme süresi | 13304 ms |
| COM çağrılarında geçen süre | 13300 ms (**%99,97**) |
| Hiçbir çağrının kapsamadığı süre | 4,4 ms (%0,03) |

**Ana bulgu:** ağaç okumanın süresi neredeyse tamamen CATIA'nın IDispatch
işlemlerinde. Yönetilen tarafın (ağaç kurma, bellek ayırma, sarmalayıcı
oluşturma) toplam payı %0,03.

Bu, önceki "yavaşlıktan bizim tarafımız sorumlu" varsayımını kesin olarak
çürüttü.

### En pahalı çağrı `Products`

`Products` çağrısı, bir ürünün **çocuk koleksiyonunu** alır. Tek başına
süren %46'sını alır. `Item` ile birlikte (%61) montajın yapısını gezen
çağrılar toplam sürenin üçte ikisinden fazlasını alır.

Bu, optimizasyon çalışmasının ilk adımı için bir öncelik sıralamasıdır:
önce `Products` çağrısının neden bu kadar pahalı olduğu araştırılmalı.

### Soğuk ve sıcak fark

İlk, soğuk çalışmada `Item` çağrısı 5,26 ms ortalama ile %33,9 pay
almıştı. Sıcak durumda `Products` öne geçti. Fark, CATIA'nın ürün
referanslarını diskten yüklediği ilk geçişi gösterir.

## Uygulanan optimizasyon

### Tek referans ilkesi

Ölçüm, her `GetTree` çağrısının **8722 referans** izlediğini gösterdi. Bu
sayı COM çağrısı sayısıyla birebir aynıydı. Nedeni: her sarmalayıcı aynı
COM nesnesini iki kez izliyordu — taban sınıf genel `AnyObject` görünümü
olarak, türetilmiş sınıf kendi arayüzü olarak.

Her izlenen referans bir `ComReference`, bir `WeakReference` ve bir **GC
handle** maliyetinde.

Değişiklik: referans nesneyi bir kez tutuyor, türetilmiş sınıflar kendi
arayüzlerine izlenen değerin cast'iyle ulaşıyor.

| Gösterge | Önce | Sonra | Değişim |
|---|---|---|---|
| Tur başına izlenen referans | 8722 | 4361 | **%50 azalma** |
| GC handle sayısı | 8722 | 4361 | %50 azalma |
| Ayrılan bellek, medyan (senaryo A) | 2 362 056 B | 2 172 632 B | −%8,0 |
| Ayrılan bellek, medyan (senaryo B) | 2 586 968 B | 2 270 136 B | −%12,2 |
| Oturum listesi (senaryo A, tur sonu) | 52 338 | 26 169 | %50 azalma |
| COM çağrısı sayısı | 8722 | 8722 | değişmedi |
| Ağaç imzası | A1B2C3D4… | A1B2C3D4… | **birebir aynı** |

Optimizasyon ağacın sırasını, instance tekrarlarını ve COM çağrısı
dizisini değiştirmedi. Ağaç imzası birebir aynı kaldı.

Duvar saat süresindeki fark gürültü sınırında kaldığı için **hız kazancı
iddia edilmedi**. Kazanç, ayrılan bellekte ve GC handle sayısındadır.

### Revizyon okumanın maliyeti

BOM gruplamasının revizyon ayrımı yapabilmesi için ağaç anlık görüntüsü
referansın revizyonunu taşımak zorunda. Bu, ağaç başına bir COM çağrısı
ekledi.

| Gösterge | Değer |
|---|---|
| Ek COM çağrısı | 1454 (%16,7) |
| Ek COM süresi | 1200 ms, çağrı süresinin %7,3'ü |
| Ek ayrılan bellek | 179 200 bayt (%8,3) |

Bu nedenle `GetTree(includeRevision: false)` seçeneği eklendi.

## Rapor dosyaları

Ölçümler `artifacts/benchmarks` altına zaman damgalı JSON ve CSV olarak
yazılır.

| Dosya | İçerik |
|---|---|
| `*.json` | Ortam, ayarlar, senaryolar, tur detayları, profil, tutarlılık kararı |
| `*.csv` | Tur başına satır, kolon başına ölçüm |

Raporda müşteri verisi bulunmaz. Belge adları, dosya yolları ve parça
numaraları yazılmaz; yalnızca yapısal sayılar, süreler ve ağacın SHA-256
imzası yer alır.

## Metodoloji notları

- **Isınma turu** varsayılan olarak bir tanedir. JIT'in ve ilk çağrının
  maliyetini ölçümden çıkarır.
- **Medyan, ortalama ve min/max birlikte raporlanır.** Varyans yüksek olduğu
  için tek bir sayı yeterli değildir.
- **Ağaç imzası her turda kontrol edilir.** Aynı ağacı üretmeyen turlar
  karşılaştırmayı geçersiz kılar.
- **Senaryo B, bağlantı dahil toplam süreyi ayrıca raparlar**, çünkü
  "ağaç okuma" ile "tur" maliyeti farklıdır.
- **Senaryo A'nın bellek artışı tek başına sızıntı kanıtı değildir.** Bu
  yüzden tur artışı kaydedilir ama "sızıntı" denmez.
- **CATIA process belleği** ayrı sütunlarda ölçülür. Process adı tahmin
  edilmez, canlı oturumun bildirdiği yürütülebilir dosya yolundan türetilir.

## Sonraki okuma

- [COM katmanı](com-interop.md) — referans takibinin nasıl çalıştığı
- [Yaşam döngüsü ve hatalar](lifecycle-and-errors.md) — hata senaryoları
