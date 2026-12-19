using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7F8C8382-D814-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComViewer3D
{
    [DispId(0x60060000)]
    IComViewpoint3D Viewpoint3D
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;

        [param: MarshalAs(UnmanagedType.Interface)]
        set;
    }

    [DispId(0x60060002)]
    void Translate(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] vector);

    [DispId(0x60060003)]
    void Rotate(
        [In, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] axis,
        [In] double angle);

    [DispId(0x60060004)]
    IComLightSources LightSources
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60060005)]
    double LightingIntensity
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }

    [DispId(0x60060007)]
    int LightingMode
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x60060009)]
    int NavigationStyle
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x6006000B)]
    int RenderingMode
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x6006000D)]
    double NearLimit
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }

    [DispId(0x6006000F)]
    double FarLimit
    {
        [return: MarshalAs(UnmanagedType.R8)]
        get;

        [param: MarshalAs(UnmanagedType.R8)]
        set;
    }

    [DispId(0x60060011)]
    int ClippingMode
    {
        [return: MarshalAs(UnmanagedType.I4)]
        get;

        [param: MarshalAs(UnmanagedType.I4)]
        set;
    }

    [DispId(0x60060013)]
    bool Foggy
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x60060015)]
    bool Ground
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }
}
