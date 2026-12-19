using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7FBD96B9-3FA0-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComWindows
{
    [DispId(0x60050000)]
    IComWindow Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
