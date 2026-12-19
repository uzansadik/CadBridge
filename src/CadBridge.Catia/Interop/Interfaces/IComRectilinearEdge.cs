using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("339F6470-31F1-11D6-8066-0010B5D44AB2")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComRectilinearEdge
{
    [DispId(0x60090000)]
    void GetOrigin(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] origin);

    [DispId(0x60090001)]
    void GetDirection(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] direction);
}
