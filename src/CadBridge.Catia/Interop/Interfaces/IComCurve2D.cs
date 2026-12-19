using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80EC7509-B0E8-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCurve2D
{
    [DispId(0x60070006)]
    void GetPointAtParam(
        [In] double parameter,
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] point);

    [DispId(0x6007000B)]
    void GetLengthAtParam(
        [In] double fromParameter,
        [In] double toParameter,
        [MarshalAs(UnmanagedType.R8)]
        ref double length);

    [DispId(0x6007000C)]
    bool IsPeriodic
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;
    }
}
