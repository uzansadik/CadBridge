using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("91D1D553-495C-11D1-A26E-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCollection
{
    [DispId(0x60040000)]
    IComApplication Application
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60040001)]
    object Parent
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60040002)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetItem(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string idName);

    [DispId(0x60040003)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x60040004)]
    int Count { get; }
}