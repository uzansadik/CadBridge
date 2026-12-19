using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7D2C8116-DC44-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComApplication
{
    [DispId(0x60050000)]
    IComDocuments Documents
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050001)]
    IComDocument ActiveDocument
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050002)]
    IComWindows Windows
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050003)]
    IComWindow ActiveWindow
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050009)]
    string FullName
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x6005000A)]
    string Path
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x6005000F)]
    int CacheSize { get; set; }

    [DispId(0x60050011)]
    bool Visible
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x60050013)]
    bool Interactive
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x60050015)]
    bool DisplayFileAlerts
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x6005001B)]
    string Caption
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x6005001F)]
    float Width { get; set; }

    [DispId(0x60050021)]
    float Height { get; set; }

    [DispId(0x60050025)]
    float Left { get; set; }

    [DispId(0x60050027)]
    float Top { get; set; }

    [DispId(0x60050032)]
    [return: MarshalAs(UnmanagedType.BStr)]
    string GetWorkbenchId();

    [DispId(0x60050036)]
    bool RefreshDisplay
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x6005002A)]
    void Quit();
}