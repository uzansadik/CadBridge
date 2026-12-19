using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7FAFF68C-2E6A-0000-0280-020AEF000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComAnyObject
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
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60040004)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetItem(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string idName);
}