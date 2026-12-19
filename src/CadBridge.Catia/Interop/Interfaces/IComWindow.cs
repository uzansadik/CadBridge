using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7FBD9AB0-6840-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComWindow
{
    [DispId(0x60050000)]
    IComViewer ActiveViewer
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050001)]
    IComViewers Viewers
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050004)]
    string Caption
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050006)]
    int Width
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x60050008)]
    int Height
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x60050011)]
    void Activate();

    [DispId(0x60050015)]
    void PrintToFile(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName);
}
