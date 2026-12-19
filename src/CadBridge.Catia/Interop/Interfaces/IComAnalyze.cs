using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("1AAB6ED4-BA82-11D1-A5E7-00A0C95AF74C")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComAnalyze
{
    [DispId(0x60050000)]
    double Mass
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;
    }

    [DispId(0x60050001)]
    double Volume
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;
    }

    [DispId(0x60050002)]
    double WetArea
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;
    }

    [DispId(0x60050003)]
    void GetGravityCenter(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] gravityCenter);

    [DispId(0x60050004)]
    void GetInertia(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] inertia);
}
