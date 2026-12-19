using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA687F-12CE-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCamera
{
    [DispId(0x60050000)]
    int Type
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }
}
