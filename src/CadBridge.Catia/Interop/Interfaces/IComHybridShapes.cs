using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("89734E01-834A-0000-0280-020C70000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComHybridShapes
{
    [DispId(0x60050000)]
    IComHybridShape Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050001)]
    IComBoundary GetBoundary(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string label);
}
