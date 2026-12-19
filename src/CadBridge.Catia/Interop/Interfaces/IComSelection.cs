using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("816AAD14-C5E5-0000-0280-030D3B000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComSelection
{
    [DispId(0x6005000E)]
    int Count
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050001)]
    void Clear();

    [DispId(0x60050010)]
    IComSelectedElement Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
