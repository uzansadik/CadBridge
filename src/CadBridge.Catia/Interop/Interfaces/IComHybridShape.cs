using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("8964042E-D4FD-0000-0280-020E60000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComHybridShape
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
