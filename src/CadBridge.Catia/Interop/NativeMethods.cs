using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop;

internal static class NativeMethods
{
    [DllImport(
        "ole32.dll",
        CharSet = CharSet.Unicode,
        ExactSpelling = true,
        PreserveSig = true)]
    internal static extern int CLSIDFromProgID(
        [MarshalAs(UnmanagedType.LPWStr)] string progId,
        out Guid clsid);

    [DllImport(
        "oleaut32.dll",
        ExactSpelling = true,
        PreserveSig = true)]
    internal static extern int GetActiveObject(
        ref Guid clsid,
        IntPtr reserved,
        [MarshalAs(UnmanagedType.IUnknown)]
        out object instance);
}