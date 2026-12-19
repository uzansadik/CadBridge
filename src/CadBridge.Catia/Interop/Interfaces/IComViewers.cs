using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA53E7-7FCB-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewers
{
    [DispId(0x60050000)]
    IComViewer Item(
        [In, MarshalAs(UnmanagedType.I4)]
        int index);
}
