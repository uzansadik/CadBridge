using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("E567225A-E83D-11D2-9265-006094B9A462")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComHybridBodies
{
    [DispId(0x60050000)]
    IComHybridBody Add();

    [DispId(0x60050001)]
    IComHybridBody Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
