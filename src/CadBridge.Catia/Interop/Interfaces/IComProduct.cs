using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("180C7AA4-5B43-11D1-A124-080009DCA4AE")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComProduct
{
    [DispId(0x60050000)]
    IComProducts Products
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005000B)]
    string PartNumber
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x6005000D)]
    string Revision
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x6005000F)]
    string Definition
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050011)]
    string Nomenclature
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050015)]
    string DescriptionRef
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050017)]
    string DescriptionInst
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x6005001A)]
    IComMove Move
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005001B)]
    IComPosition Position
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005001C)]
    IComAnalyze Analyze
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x6005001E)]
    void Update();

    [DispId(0x6005001F)]
    IComProduct ReferenceProduct
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050020)]
    object Parameters
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050021)]
    object UserRefProperties
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050022)]
    object Relations
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050008)]
    [return: MarshalAs(UnmanagedType.VariantBool)]
    bool HasAMasterShapeRepresentation();

    [DispId(0x6005000A)]
    [return: MarshalAs(UnmanagedType.BStr)]
    string GetMasterShapeRepresentationPathName();

    [DispId(0x60050029)]
    short GetNumberOfShapes();
}