using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("6B70F3B3-6BCF-11D1-A280-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComConstraints
{
    [DispId(0x60050000)]
    int BrokenConstraintsCount
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050001)]
    int UnUpdatedConstraintsCount
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050005)]
    IComConstraint Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
