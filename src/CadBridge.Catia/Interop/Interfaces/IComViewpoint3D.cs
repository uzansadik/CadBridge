using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("809B55CA-39CC-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewpoint3D
{
    [DispId(0x60050000)]
    void GetOrigin(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] origin);

    [DispId(0x60050001)]
    void PutOrigin(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] origin);

    [DispId(0x60050002)]
    double FocusDistance
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }

    [DispId(0x60050004)]
    void GetSightDirection(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] sight);

    [DispId(0x60050005)]
    void PutSightDirection(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] sight);

    [DispId(0x60050006)]
    void GetUpDirection(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] up);

    [DispId(0x60050007)]
    void PutUpDirection(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] up);

    [DispId(0x60050008)]
    int ProjectionMode
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x6005000A)]
    double Zoom
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }

    [DispId(0x6005000C)]
    double FieldOfView
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }
}
