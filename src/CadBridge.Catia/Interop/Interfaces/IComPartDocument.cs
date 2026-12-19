using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("818C8B33-806B-0000-0280-030D3B000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPartDocument
{
    [DispId(0x60060000)]
    IComPart Part
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60060001)]
    IComProduct Product
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }
}
