using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("DBC3C6D0-D7CB-11D3-85A0-00108301432B")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComAxisSystems
{
    [DispId(0x60050000)]
    IComAxisSystem Add();

    [DispId(0x60050001)]
    IComAxisSystem Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
