using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("FC7949EE-BC89-11D5-A396-00D0B7AC7ADB")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComShapeInstance
{
    [DispId(0x60060004)]
    int InputsCount
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x6006000B)]
    int OutputsCount
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60060008)]
    int ParametersCount
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60060005)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetInputFromPosition(
        [In, MarshalAs(UnmanagedType.I4)]
        int position);
}
