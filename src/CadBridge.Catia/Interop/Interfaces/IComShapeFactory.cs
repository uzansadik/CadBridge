using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("81463C0E-BBCA-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComShapeFactory
{
    [DispId(0x60060000)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object AddNewPad(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComSketch sketch,
        [In] double height);

    [DispId(0x60060001)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object AddNewPocket(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComSketch sketch,
        [In] double height);

    [DispId(0x60060002)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object AddNewPadFromRef(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComReference profile,
        [In] double height);

    [DispId(0x60060003)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object AddNewPocketFromRef(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComReference profile,
        [In] double height);
}
