using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("50884DF4-9405-11D1-A5E2-00A0C95AF74C")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPosition
{
    [DispId(0x60060000)]
    void SetComponents(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] components);

    [DispId(0x60060001)]
    void GetComponents(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] components);
}
