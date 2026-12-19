using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("633D122D-51C9-11D1-A271-0000F87546FD")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComParameter
{
    [DispId(0x60040002)]
    string Name
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;

        [param: MarshalAs(UnmanagedType.BStr)]
        set;
    }

    [DispId(0x60050001)]
    [return: MarshalAs(UnmanagedType.BStr)]
    string ValueAsString();

    [DispId(0x60050003)]
    bool ReadOnly
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;
    }
}
