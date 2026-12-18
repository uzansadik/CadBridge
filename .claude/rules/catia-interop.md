# CATIA V5 COM kuralları

## Interface eklerken

- B32 üzerinde OleView ile alınan IDL’yi esas al. Library GUID, coclass CLSID ve interface IID farklıdır. GUID, DISPID, enum değerleri, parametre yönleri ve pointer derinliğini tahmin etme. Eksikse yalnızca gerekli IDL bloğunu iste.
- Mevcut model `[ComImport]`, `[Guid]`, `[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]` ve `[DispId]` kullanır. C# çağrısı tip denetimlidir. COM çağrısı IDispatch üzerinden gerçekleşir. Kısmi tanımı doğrudan InterfaceIsDual yapma. Vtable için kalıtım, sıra ve bütün ABI imzaları gerekir.
- `[out, retval] BSTR*` için string, VARIANT_BOOL için bool/VariantBool, COM long için int kullan. `[in] BSTR*` ve `VARIANT*` parametrelerini ayrı incele. Documents.Item için test edilen desen `[In, MarshalAs(UnmanagedType.Struct)] ref object`. SaveAs, ExportData ve BSTR setter’larını ayrı test et.
- SAFEARRAY kullanan çağrılarda eleman türünü, boyutları, yönü ve indeksleri doğrula. Başarısız COM çağrısını sessizce boş değerle maskeleme. Hata bağlamında işlem adı, HRESULT ve asıl exception korunsun.

## Oturum ve nesneler

- `CatiaApplication.Connect()` çalışan oturuma bağlanır. `Start()` COM aktivasyonu ister. Ayrı bir CATIA process’i veya tek başına sahiplik varsayma.
- Her bağlantının kendi ComSession nesnesi vardır. Session ve canlı wrapper’lar oluşturuldukları STA thread’inde kullanılır ve dispose edilir. COM erişimini Task.Run içine taşıma. İş parçacıkları arasında bağımsız managed snapshot aktar.
- Wrapper oluştururken aynı Session ilk parametre olarak aktarılır. COM erişimi `ComReference<T>.Value` üzerinden VerifyAccess kontrolünden geçer. Ham COM nesnelerini public API’ye çıkarma. Farklı CadBridge session’ları arasında nesne aktarımını reddet.
- Dispose wrapper erişimini sonlandırır. CATIA’yı ve açık belgeleri kapatmaz. Quit ve Close yalnızca açıkça istendiğinde çağrılır. Paylaşılan RCW’lerde zorla ReleaseComObject, FinalReleaseComObject veya üretim kodunda GC.Collect kullanma.
- WeakReference takibi nesnelerin hemen serbest kalacağını garanti etmez. Ölçüm yapılmadan bellek iyileşmesi iddia etme. Session dispose edilmesi ile CATIA’nın dışarıdan kapanması farklı durumlardır.

## Koleksiyonlar ve ürün ağacı

- AnyObject ve Collection farklı IID ve DISPID değerlerine sahiptir. Document ve Product, CatiaObject tabanını kullanır. Koleksiyonlar CatiaCollection<T> üzerinden yürür.
- Count değerini dolaşım başında bir kez oku. İndeksler 1’den başlar. Item(int/string) ile indexer birlikteyse IndexerName kullan. İki overload aynı adı taşımalı. Mevcut adlar DocumentAt ve ProductAt.
- Root için Product.PartNumber, component için ReferenceProduct.PartNumber oku. Name, instance adı olarak korunur. Instance adındaki son eki silerek PartNumber türetme. Aynı referansın birden fazla kullanımını kaybetme. Tekrar eden referansları küresel bir visited set ile atlama.
- GetTree sonucu COM içermeyen ProductTreeNode olmalı. IsLeaf yalnızca Children.Count == 0 anlamını taşır. Belge türü ve üretim sınıfını bundan çıkarma. Dosya yolu boş olabilir.
