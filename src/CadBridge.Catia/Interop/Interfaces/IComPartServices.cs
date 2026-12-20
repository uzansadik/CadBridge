using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

/// <summary>
/// The part services of CATIA.
/// </summary>
/// <remarks>
/// <para>
/// The interface is declared as a dual interface in the type
/// library, so the members are called through IDispatch. The
/// <c>GetSubElements</c> member returns the
/// <see cref="IComReferences"/> collection of the information
/// library, whose items are the boundaries of the shape.
/// </para>
/// <para>
/// The return type is <see cref="object"/> and not the collection
/// interface. The COM binder of .NET cannot convert a returned
/// COM object into an arbitrary interface type, it only knows the
/// interfaces the object already implements. A declared interface
/// return type therefore fails with
/// <c>DISP_E_PARAMNOTFOUND</c> before the call reaches CATIA. The
/// wrapper casts the result instead.
/// </para>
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
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetSubElements(
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);

    [DispId(0x60050001)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetNearSubElements(
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object element,
        [In] int dimension,
        [In, MarshalAs(UnmanagedType.IDispatch)]
        object nearElement,
        [In, MarshalAs(UnmanagedType.VariantBool)]
        bool duplicates);
}
