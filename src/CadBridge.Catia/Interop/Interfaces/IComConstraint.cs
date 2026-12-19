using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("CAC0042A-6BD0-11D1-A280-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComConstraint
{
    [DispId(0x60050000)]
    int Type
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050002)]
    int Mode
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x60050012)]
    int Status
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050019)]
    bool IsInactive
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;
    }
}
