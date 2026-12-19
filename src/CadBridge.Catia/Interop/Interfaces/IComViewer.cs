using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80BA5F08-1DAB-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewer
{
    [DispId(0x60050000)]
    bool FullScreen
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x60050002)]
    void GetBackgroundColor(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] color);

    [DispId(0x60050003)]
    void PutBackgroundColor(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] color);

    [DispId(0x60050004)]
    int Width
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050005)]
    int Height
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;
    }

    [DispId(0x60050006)]
    void Update();

    [DispId(0x60050007)]
    void Reframe();

    [DispId(0x60050008)]
    void ZoomIn();

    [DispId(0x60050009)]
    void ZoomOut();

    [DispId(0x6005000A)]
    void CaptureToFile(
        [In] int format,
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string file);

    [DispId(0x6005000B)]
    [return: MarshalAs(UnmanagedType.Interface)]
    IComCamera NewCamera();

    [DispId(0x6005000C)]
    void Activate();
}
