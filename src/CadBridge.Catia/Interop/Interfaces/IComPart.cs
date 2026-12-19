using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("D402D912-39A4-11D1-A26C-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPart
{
    [DispId(0x60050000)]
    IComBody MainBody
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;

        [param: MarshalAs(UnmanagedType.Interface)]
        set;
    }

    [DispId(0x60050004)]
    IComBodies Bodies
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050005)]
    IComHybridBodies HybridBodies
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050006)]
    object ShapeFactory
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x6005001E)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetCustomerFactory(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string factoryIid);

    [DispId(0x6005000A)]
    IComGeometricElements GeometricElements
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050010)]
    IComAxisSystems AxisSystems
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050011)]
    IComOriginElements OriginElements
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005000B)]
    IComConstraints Constraints
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005000C)]
    IComRelations Relations
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050012)]
    double Density
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;
    }

    [DispId(0x6005000D)]
    IComParameters Parameters
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050013)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object CreateReferenceFromName(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string label);

    [DispId(0x60050014)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object CreateReferenceFromGeometry(
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object element);

    [DispId(0x60050015)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object CreateReferenceFromObject(
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object element);

    [DispId(0x6005001D)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object CreateReferenceFromBRepName(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string label,
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object context);

    [DispId(0x60050016)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object FindObjectByName(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string name);

    [DispId(0x60050017)]
    void Update();
}
