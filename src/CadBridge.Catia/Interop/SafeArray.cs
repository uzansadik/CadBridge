using System.Globalization;

namespace CadBridge.Catia.Interop;

/// <summary>
/// Helpers for the COM methods that use a SAFEARRAY(VARIANT).
/// CATIA passes coordinates, directions and axis data as a safe array
/// of variants. The IDL marks those parameters as [in, out], which
/// means the callee may replace the array with a new one. The managed
/// signature therefore passes the array by reference so that a
/// resized array is copied back.
/// </summary>
internal static class SafeArray
{
    /// <summary>
    /// The number of values in a CATIA coordinate: X, Y and Z.
    /// </summary>
    internal const int CoordinateLength = 3;

    /// <summary>
    /// Calls a COM method that fills a safe array.
    /// </summary>
    internal delegate void Call(ref object[] values);

    /// <summary>
    /// Calls a COM method that fills a safe array and returns the
    /// numbers it wrote.
    /// </summary>
    internal static double[] Read(
        Call call,
        int length)
    {
        var buffer = new object[length];

        call(ref buffer);

        var result = new double[buffer.Length];

        for (int index = 0; index < buffer.Length; index++)
        {
            result[index] = ToDouble(buffer[index]);
        }

        return result;
    }

    private static double ToDouble(object? value)
    {
        return value switch
        {
            null => 0,
            double number => number,
            int number => number,
            float number => number,
            decimal number => (double)number,
            _ => Convert.ToDouble(value, CultureInfo.InvariantCulture),
        };
    }
}
