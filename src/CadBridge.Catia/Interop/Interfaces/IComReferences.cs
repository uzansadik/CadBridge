using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("2636C5B8-4F03-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComReferences
{
    [DispId(0x60040004)]
    int Count
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050000)]
    IComReference Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
