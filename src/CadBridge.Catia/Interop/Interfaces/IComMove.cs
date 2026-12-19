using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("8DB9CA92-9403-11D1-A5E2-00A0C95AF74C")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComMove
{
    [DispId(0x60050000)]
    IComMove MovableObject
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050001)]
    void Apply(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] transformation);
}
