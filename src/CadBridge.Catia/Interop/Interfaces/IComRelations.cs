using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("BFB06FF8-5478-11D1-A272-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComRelations
{
    [DispId(0x60040004)]
    int Count
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050006)]
    IComRelation Item(
        [In, MarshalAs(UnmanagedType.Struct)]
        ref object index);
}
