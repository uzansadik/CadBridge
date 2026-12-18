using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7FBD9BE6-3CBE-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComDocuments
{
    [DispId(0x60050000)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComDocument Add(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string docType);

    [DispId(0x60050001)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComDocument Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050002)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComDocument Open(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName);

    [DispId(0x60050003)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComDocument Read(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName);

    [DispId(0x60050004)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComDocument NewFrom(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName);
}