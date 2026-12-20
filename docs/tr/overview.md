---
lang: tr
---

# Genel bakış

## Sorun

CATIA V5, COM üzerinden otomatikleştirilebilen bir CAD sistemidir. Uygulama
modeli klasik IDispatch'tir: her şey bir `IDispatch` çağrısı, her metot bir
DISPID ile adreslenir. Bu model .NET'te kullanılabilir ama ham hâliyle
kullanılabilir değildir:

- **Thread sahipliği.** CATIA tek iş parçacıklı bir apartment'ta (STA)
  çalışır. Bir COM nesnesine yalnızca onu sahiplenen thread'den erişilebilir.
  Yanlış thread'den yapılan her çağrı belirsiz bir hata verir.
- **Yaşam döngüsü.** RCW'ler (runtime COM wrapper) serbest bırakılmazsa
  COM referans sayacı şişer. Kütüphane, `ReleaseComObject` çağırmak yerine
  yönetilen referansı bırakmayı tercih eder.
- **Tip güvenliği.** `dynamic` ile çağrılmak, hatayı çalışma zamanına
  bırakır. Yanlış DISPID veya yanlış parametre tipi üretimde değil,
  müşterinin makinesinde patlar.
- **Hata anlamlandırma.** Ham `COMException` mesajları hangi adımın
  başarısız olduğunu söylemez.

## Yaklaşım

CadBridge.Catia bu dört sorunu kütüphane içinde çözer ve tüketiciye üç kural
bırakır:

1. Oturumu **tek bir STA thread'de** aç ve kullan.
2. Canlı COM nesnelerini **thread dışına çıkarma**; yönetilen anlık
   görüntüleri çıkar.
3. `Dispose` çağrıldığında oturumun erişimi **kapatılır**, ama CATIA ve
   açık belgeler kapatılmaz.

## Katmanlar

```
┌──────────────────────────────────────────────────────────┐
│  Public API                                               │
│  CatiaApplication, Document, ProductDocument,             │
│  Product, ProductCollection, DocumentCollection,          │
│  ProductTreeNode, ProductTreeSummary, ProductTreeBomEntry │
├──────────────────────────────────────────────────────────┤
│  Yönetilen anlık görüntü                                   │
│  ProductTreeNode: Name, PartNumber, Revision, Children    │
│  COM referansı yok, thread bağımsız, oturumdan bağımsız    │
├──────────────────────────────────────────────────────────┤
│  Sarmalayıcılar                                            │
│  CatiaObject, CatiaCollection<T>                          │
│  Her biri bir COM çağrısını sarmalar, thread'e bağlıdır    │
├──────────────────────────────────────────────────────────┤
│  Oturum                                                    │
│  ComSession: thread sahipliği, dispose, takip sayacları     │
│  ComReference: tek bir COM nesnesine verilen referans      │
├──────────────────────────────────────────────────────────┤
│  COM sözleşmeleri                                           │
│  IComApplication, IComDocument, IComProduct, IComProducts, │
│  IComCollection, IComAnyObject                            │
│  Elle yazılmış, IDispatch tabanlı, DISPID doğrulanmış      │
└──────────────────────────────────────────────────────────┘
```

Her katman tek bir iş yapar ve altındakine güvenir. Örneğin
`Product.PartNumber` yalnızca `Com.PartNumber` çağırır; oturum kontrolü
`ComReference` içinde, thread kontrolü `ComSession` içindedir.

## Tasarım kararları

### Oturum nesne yaşam döngüsünün sahibidir

`CatiaApplication` bir `ComSession` oluşturur. Session, kendisine ait olmayan
hiçbir COM nesnesini tanımaz; her wrapper kendi session'ına referans verilerek
oluşturulur. Böylece oturum dispose edildiğinde ona ait bütün wrapper'lar
geçersizleşir ve erişim `ObjectDisposedException` ile reddedilir.

### Sarmalayıcı ince bir görünümtür

`CatiaObject` bir COM nesnesini sarar ve `Name` özelliğini sunar. Türetilmiş
sınıflar (`Product`, `Document`, `ProductDocument`) kendi arayüzlerini de
ekler. Hiçbir sarmalayıcı durum tutmaz; hepsi COM'dan okur.

Türetilmiş sınıflar kendi COM referanslarını **ayrıca izlemiyor**. Taban
sınıf nesneyi bir kez tutar, türetilmiş sınıf kendi arayüzüne izlenen değerin
cast'iyle ulaşır. Bu tasarımın ölçülmüş sonucu, ağaç başına 8722 yerine 4361
referans izlenmesidir. Ayrıntı [ölçüm belgesinde](measurement-and-performance.md).

### Anlık görüntü COM'dan bağımsızdır

`ProductTreeNode` yalnızca `string`, `IReadOnlyList<ProductTreeNode>` ve revizyon
alanı taşır. Hiçbir COM referansı içermez. Bu sayede:

- Oturum kapandıktan sonra okunabilir.
- Herhangi bir thread'den okunabilir.
- Serileştirilebilir, karşılaştırılabilir, özetlenebilir.

Anlık görüntü ağacının her düğümü için bir SHA-256 imzası üretilir. İki
okuma aynı ağacı ürettiyse imzalar eşittir. Bu, "montaj değişti mi"
sorusunu dosya yollarını karşılaştırmadan cevaplamak için kullanılır.

### Kütüphane iş kuralları taşımaz

Kütüphanede şirket, müşteri, ERP veya kullanıcı arayüzüne ait hiçbir kural
yoktur. "BOM gruplaması nasıl yapılır" gibi iş kararları kütüphaneye değil,
tüketiciye aittir. Kütüphane yalnızca ölçülebilir, açıklanabilir bir kural
sunar (bkz. [BOM belgesi](product-tree-and-bom.md)).

### Public API yüzeyi öngörülebilir tutulur

Public yüzey alanlara göre gruplanır. Yeni bir üye eklemek için mevcut bir
imzanın sessizce değiştirilmesi gerekmez; değişiklikler eklemeyle yapılır.
`Item()` ve indexer davranışı, bir tabanlı indeksler ve mevcut uyarı
belgeleri korunur.

## Genel amaçlılık sınırı

Kütüphane CATIA V5'e özgüdür ve şunları **yapmaz**:

- Dosya yolu yönetimi, klasör ağacı tarama, sürüm kontrolü
- Rapor üretimi, e-posta, ERP veya veritabanı entegrasyonu
- Kullanıcı arayüzü
- Otomatik başlatma, uzaktan kumanda veya dağıtım

Bu tür ihtiyaçlar tüketici uygulamasında yaşar. Kütüphane yalnızca
"CATIA'yı güvenli ve ölçülebilir biçimde sorgulamak" işini yapar.

## Public API özeti

| Alan | Tipler |
|---|---|
| Oturum | `CatiaApplication`, `CatiaSessionStatistics`, `CatiaConnectionException` |
| Taban | `CatiaObject`, `CatiaCollection<T>` |
| Belgeler | `Document`, `DocumentCollection`, `ProductDocument`, `PartDocument`, `Selection`, `SelectedElement` |
| Ürünler | `Product`, `ProductCollection`, `ProductTreeNode`, `ProductTreeSummary`, `ProductTreeBomEntry` |
| Parçalar | `Part`, `Body`, `BodyCollection`, `HybridBody`, `HybridBodyCollection`, `Shape`, `ShapeCollection`, `Solid`, `ShapeInstance`, `AxisSystem`, `AxisSystemCollection`, `OriginElements`, `GeometricElement`, `GeometricElementCollection`, `GeometricType`, `Analyze`, `ShapeFactory`, `PartDesignFeature`, `PartServices`, `Position`, `Move` |
| Geometri | `Sketch`, `SketchCollection`, `Constraint`, `ConstraintCollection`, `ConstraintType`, `ConstraintMode`, `ConstraintStatus`, `Factory2D`, `Geometry2D`, `Curve2D`, `Line2D`, `Point2D`, `Circle2D` |
| Topoloji | `Boundary`, `Face`, `PlanarFace`, `CylindricalFace`, `Edge`, `RectilinearEdge`, `Vertex`, `Reference`, `ReferenceCollection` |
| Bilgi | `Parameter`, `ParameterCollection`, `ParameterSet`, `Relation`, `RelationCollection` |
| Görüntüleme | `Window`, `WindowCollection`, `Viewer`, `Viewer2D`, `Viewer3D`, `ViewerCollection`, `Viewpoint2D`, `Viewpoint3D`, `Camera`, `CameraCollection`, `LightSource`, `LightSourceCollection`, `CaptureFormat`, `CameraType`, `ProjectionMode`, `LightingMode`, `NavigationStyle`, `RenderingMode`, `ClippingMode` |

## Sonraki okuma

- [COM katmanı](com-interop.md) — sözleşmeler nasıl doğrulandı, thread kuralları nasıl uygulanıyor
- [Ürün ağacı ve BOM](product-tree-and-bom.md) — anlık görüntü modeli ve gruplama kuralı
- [Ölçüm ve performans](measurement-and-performance.md) — sayıların nereden geldiği
