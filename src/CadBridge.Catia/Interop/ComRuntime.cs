using System.Runtime.InteropServices;

namespace CadBridge.Catia.Interop;

internal static class ComRuntime
{
    public static T GetActiveObject<T>(string progId)
        where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(progId);

        if (Type.GetTypeFromProgID(progId) is null)
        {
            throw new InvalidOperationException(
                $"COM application '{progId}' is not registered.");
        }

        var result = NativeMethods.CLSIDFromProgID(
            progId,
            out var clsid);

        Marshal.ThrowExceptionForHR(result);

        result = NativeMethods.GetActiveObject(
            ref clsid,
            IntPtr.Zero,
            out var instance);

        Marshal.ThrowExceptionForHR(result);

        return Cast<T>(instance, progId);
    }

    public static T CreateInstance<T>(string progId)
        where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(progId);

        var type = Type.GetTypeFromProgID(
            progId,
            throwOnError: true)!;

        var instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException(
                $"Could not create COM instance '{progId}'.");

        return Cast<T>(instance, progId);
    }

    private static T Cast<T>(object instance, string progId)
        where T : class
    {
        return instance as T
            ?? throw new InvalidCastException(
                $"COM object '{progId}' does not implement " +
                $"'{typeof(T).Name}'.");
    }
}