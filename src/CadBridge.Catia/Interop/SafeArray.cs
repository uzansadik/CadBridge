using System.Globalization;

namespace CadBridge.Catia.Interop;

/// <summary>
/// Helpers for the COM methods that fill a SAFEARRAY(VARIANT).
/// CATIA passes coordinates, directions and axis data as a safe array
/// of variants. The caller allocates the array and CATIA fills it, so
/// the length has to match what CATIA expects.
/// </summary>
internal static class SafeArray
{
    /// <summary>
    /// The number of values in a CATIA coordinate: X, Y and Z.
    /// </summary>
    internal const int CoordinateLength = 3;

    /// <summary>
    /// Calls a COM method that fills a safe array and returns the
    /// numbers it wrote.
    /// </summary>
    internal static double[] Read(
        Action<object[]> call,
        int length)
    {
        var buffer = new object[length];

        call(buffer);

        var result = new double[length];

        for (int index = 0; index < length; index++)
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
