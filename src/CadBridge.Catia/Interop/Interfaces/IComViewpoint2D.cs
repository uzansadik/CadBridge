using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA69B0-6CA4-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewpoint2D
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
    double Zoom
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }
}
