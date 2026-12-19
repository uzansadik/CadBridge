using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("81799037-B0F2-0000-0280-030D3B000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComReference
{
    [DispId(0x60050000)]
    string DisplayName
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x60050001)]
    IComReference ComposeWith(
        [In, MarshalAs(UnmanagedType.Interface)]
        IComReference reference);
}
