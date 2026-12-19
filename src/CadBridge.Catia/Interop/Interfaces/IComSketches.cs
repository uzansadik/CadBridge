using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("680371C6-3B2B-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComSketches
{
    [DispId(0x60050001)]
    IComSketch Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050002)]
    IComBoundary GetBoundary(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string label);
}
