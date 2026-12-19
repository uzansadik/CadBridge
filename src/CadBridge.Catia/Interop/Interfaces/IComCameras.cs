using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA682E-7C1B-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCameras
{
    [DispId(0x60040004)]
    int Count
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050000)]
    IComCamera Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);

    [DispId(0x60050001)]
    void Remove(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
