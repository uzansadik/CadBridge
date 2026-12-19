using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA6760-FB5E-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComLightSources
{
    [DispId(0x60040004)]
    int Count
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050000)]
    IComLightSource Item([In] int index);

    [DispId(0x60050001)]
    IComLightSource Add();

    [DispId(0x60050002)]
    void Remove([In] int index);
}
