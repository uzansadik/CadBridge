using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("6EF9EAD4-7378-11D4-85B4-00508B675233")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComSelectedElement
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
