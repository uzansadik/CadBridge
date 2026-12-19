using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("6ECEC8A4-6A86-11D1-A280-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComGeometricElements
{
    [DispId(0x60050000)]
    IComGeometricElement Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
