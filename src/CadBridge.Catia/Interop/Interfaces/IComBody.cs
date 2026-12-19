using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("F5303B8F-39AD-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComBody
{
    [DispId(0x60050000)]
    IComShapes Shapes
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050001)]
    IComSketches Sketches
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }
}
