using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("D402D912-39A4-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPart
{
    [DispId(0x60050000)]
    IComBody MainBody
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;

        [param: MarshalAs(UnmanagedType.Interface)]
        set;
    }

    [DispId(0x60050004)]
    IComBodies Bodies
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050017)]
    void Update();
}
