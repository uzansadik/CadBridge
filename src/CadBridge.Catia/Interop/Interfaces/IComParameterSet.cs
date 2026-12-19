using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("BB818311-B192-46BE-ABCD-B55ED69DD092")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComParameterSet
{
    [DispId(0x60040002)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050002)]
    IComParameters AllParameters
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }
}
