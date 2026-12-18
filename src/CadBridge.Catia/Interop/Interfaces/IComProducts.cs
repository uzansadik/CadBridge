using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("01B73398-5B43-11D1-A124-080009DCA4AE")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComProducts
{
    [DispId(0x60050000)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComProduct AddComponent(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComProduct referenceProduct);

    [DispId(0x60050001)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComProduct AddNewProduct(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string partNumber);

    [DispId(0x60050002)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComProduct AddExternalComponent(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComDocument productDocument);

    [DispId(0x60050003)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComProduct AddNewComponent(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string documentType,

        [In, MarshalAs(UnmanagedType.BStr)]
        ref string partNumber);

    [DispId(0x60050004)]
    void Remove(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050005)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComProduct Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}