using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop.Interfaces;

[ComImport]
[Guid("80EC75FA-AE47-0000-0280-030BA6000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
internal interface IComFactory2D
{
    [DispId(0x60050000)]
    IComPoint2D CreatePoint(
        [In] double x,
        [In] double y);

    [DispId(0x60050002)]
    IComLine2D CreateLine(
        [In] double x1,
        [In] double y1,
        [In] double x2,
        [In] double y2);

    [DispId(0x60050004)]
    IComCircle2D CreateClosedCircle(
        [In] double centerX,
        [In] double centerY,
        [In] double radius);
}
