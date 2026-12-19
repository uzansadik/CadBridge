using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

/// <summary>
/// The part services of CATIA.
/// </summary>
/// <remarks>
/// The interface is an old style vtable interface. CATIA does not
/// expose it through IDispatch, so the members are called through the
/// vtable and the declaration has to follow the order of the type
/// library: the members of the base interface first, then the own
/// members.
/// </remarks>
[ComImport]
[Guid("116B88F3-C75A-4DEB-88E8-3E3B8FDFA215")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IComPartServices
{
    // AnyObject

    [DispId(0x60040000)]
    IComApplication Application
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60040001)]
    object Parent
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60040002)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60040004)]
    [return: MarshalAs(UnmanagedType.Interface)]
    object GetItem(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string idName);

    // PartServices

    [DispId(0x60050000)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComReferences GetSubElements(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);

    [DispId(0x60050001)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComReferences GetNearSubElements(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject nearElement,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);
}