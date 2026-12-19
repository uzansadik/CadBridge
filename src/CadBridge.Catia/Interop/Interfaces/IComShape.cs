using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("2F7D87A9-3FF6-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComShape
{
    [DispId(0x60040002)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }
}
