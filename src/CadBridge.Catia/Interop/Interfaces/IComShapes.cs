using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("4865577D-3FF7-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComShapes
{
    [DispId(0x60050000)]
    IComShape Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050001)]
    IComBoundary GetBoundary(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string label);
}
