using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("C146DF2A-8E08-11D3-859A-00108301432B")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComSolid
{
    [DispId(0x60060000)]
    object SourceElement
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60060002)]
    object SourceProduct
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }
}
