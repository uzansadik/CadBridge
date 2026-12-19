using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80EC7586-E146-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCircle2D
{
    [DispId(0x60080002)]
    double Radius
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;
    }

    [DispId(0x60080004)]
    void GetCenter(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] center);
}
