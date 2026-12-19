using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("29A45170-31F0-11D6-8066-0010B5D44AB2")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComCylindricalFace
{
    [DispId(0x60080000)]
    void GetOrigin(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] origin);

    [DispId(0x60080001)]
    void GetDirection(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] direction);
}
