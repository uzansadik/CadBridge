using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("49EC1846-E827-11D2-9265-006094B9A462")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComHybridBody
{
    [DispId(0x60040002)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050000)]
    IComGeometricElements GeometricElements
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050001)]
    IComHybridShapes HybridShapes
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050002)]
    IComBodies Bodies
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050003)]
    IComHybridBodies HybridBodies
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050004)]
    IComSketches HybridSketches
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }
}
