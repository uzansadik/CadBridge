using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("336FCB1B-6A84-11D1-A280-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComOriginElements
{
    [DispId(0x60050000)]
    object PlaneXY
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050001)]
    object PlaneYZ
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050002)]
    object PlaneZX
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }
}
