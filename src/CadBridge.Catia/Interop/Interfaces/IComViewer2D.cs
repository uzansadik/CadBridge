using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA7F3C-060B-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewer2D
{
    [DispId(0x60060000)]
    IComViewpoint2D Viewpoint2D
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;

        [param: MarshalAs(UnmanagedType.Interface)]
        set;
    }
}
