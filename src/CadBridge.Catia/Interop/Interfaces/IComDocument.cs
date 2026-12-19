using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("7FBD9D5A-CFBA-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComDocument
{
    [DispId(0x60050000)]
    string FullName
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x60050001)]
    string Path
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x60050002)]
    bool ReadOnly
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;
    }

    [DispId(0x60050003)]
    bool Saved
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;
    }

    [DispId(0x60050004)]
    bool SeeHiddenElements
    {
        [return: MarshalAs(UnmanagedType.VariantBool)]
        get;

        [param: MarshalAs(UnmanagedType.VariantBool)]
        set;
    }

    [DispId(0x60050006)]
    IComCameras Cameras
    {
        [return: MarshalAs(UnmanagedType.Interface)]
        get;
    }

    [DispId(0x60050007)]
    object Selection
    {
        [return: MarshalAs(UnmanagedType.IDispatch)]
        get;
    }

    [DispId(0x60050008)]
    string CurrentLayer
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x6005000A)]
    string CurrentFilter
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        get;
    }

    [DispId(0x60050011)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object NewWindow();

    [DispId(0x60050012)]
    void Activate();

    [DispId(0x60050013)]
    void Save();

    [DispId(0x60050014)]
    void SaveAs(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName);

    [DispId(0x60050015)]
    void ExportData(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string fileName,

        [In, MarshalAs(UnmanagedType.BStr)]
        ref string format);

    [DispId(0x60050016)]
    void Close();

    [DispId(0x60050017)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetWorkbench(
        [In, MarshalAs(UnmanagedType.BStr)]
        ref string workbenchName);
}