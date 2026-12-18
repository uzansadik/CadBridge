using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("C9090BFC-5B42-11D1-A124-080009DCA4AE")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComProductDocument
{
    [DispId(0x60060000)]
    IComProduct Product
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }
}