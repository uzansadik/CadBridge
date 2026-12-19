using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

/// <summary>
/// The part services of CATIA.
/// </summary>
/// <remarks>
/// The interface is declared as a dual interface in the type
/// library, so the members are called through IDispatch. The
/// <c>GetSubElements</c> member returns the
/// <see cref="IComReferences"/> collection of the information
/// library, whose items are the boundaries of the shape.
/// </remarks>
[ComImport]
[Guid("116B88F3-C75A-4DEB-88E8-3E3B8FDFA215")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComPartServices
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
    IComReferences GetSubElements(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);

    [DispId(0x60050001)]
    IComReferences GetNearSubElements(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.Interface)]
        IComAnyObject nearElement,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);
}
