using System.Globalization;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents an axis system of a part.
/// </summary>
public sealed class AxisSystem : CatiaObject
{
    internal AxisSystem(
        ComSession session,
        IComAxisSystem com)
        : base(session, com, nameof(IComAxisSystem))
    {
    }

    private IComAxisSystem Com => View<IComAxisSystem>();

    /// <summary>
    /// Gets or sets whether this axis system is the current one.
    /// </summary>
    public bool IsCurrent
    {
        get => Com.IsCurrent;
        set => Com.IsCurrent = value;
    }

    /// <summary>
    /// Gets the origin of the axis system.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetOrigin()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetOrigin(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Gets the direction vectors of the axis system.
    /// The arrays hold the X, Y and Z values of the X and the Y axis.
    /// </summary>
    public (double[] X, double[] Y) GetVectors()
    {
        var x = new object[SafeArray.CoordinateLength];
        var y = new object[SafeArray.CoordinateLength];

        Com.GetVectors(ref x, ref y);

        return (ToNumbers(x), ToNumbers(y));
    }

    /// <summary>
    /// Gets the X axis of the axis system.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetXAxis() => ReadAxis(Com.GetXAxis);

    /// <summary>
    /// Gets the Y axis of the axis system.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetYAxis() => ReadAxis(Com.GetYAxis);

    /// <summary>
    /// Gets the Z axis of the axis system.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetZAxis() => ReadAxis(Com.GetZAxis);

    private double[] ReadAxis(SafeArray.Call read)
    {
        return SafeArray.Read(read, SafeArray.CoordinateLength);
    }

    private static double[] ToNumbers(object[] values)
    {
        var result = new double[values.Length];

        for (int index = 0; index < values.Length; index++)
        {
            result[index] = values[index] is null
                ? 0
                : Convert.ToDouble(
                    values[index],
                    CultureInfo.InvariantCulture);
        }

        return result;
    }
}
