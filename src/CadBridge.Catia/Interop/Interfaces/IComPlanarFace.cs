using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("1B7551D0-1BE1-11D6-8060-0010B5D44AB2")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPlanarFace
{
    [DispId(0x60080000)]
    void GetOrigin(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] origin);

    [DispId(0x60080001)]
    void GetFirstAxis(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] axis);

    [DispId(0x60080002)]
    void GetSecondAxis(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] axis);
}
