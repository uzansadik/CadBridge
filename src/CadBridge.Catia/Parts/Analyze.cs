using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the physical analysis of a product.
/// The values follow the unit system of the product.
/// </summary>
public sealed class Analyze : CatiaObject
{
    internal Analyze(
        ComSession session,
        IComAnalyze com)
        : base(session, com, nameof(IComAnalyze))
    {
    }

    private IComAnalyze Com => View<IComAnalyze>();

    /// <summary>
    /// Gets the mass of the product.
    /// </summary>
    public double Mass => Com.Mass;

    /// <summary>
    /// Gets the volume of the product.
    /// </summary>
    public double Volume => Com.Volume;

    /// <summary>
    /// Gets the wet area of the product.
    /// </summary>
    public double WetArea => Com.WetArea;

    /// <summary>
    /// Gets the gravity centre of the product.
    /// The array holds the X, Y and Z values.
    /// </summary>
    public double[] GetGravityCenter()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetGravityCenter(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// The number of values in the inertia matrix of CATIA.
    /// </summary>
    public const int InertiaLength = 9;

    /// <summary>
    /// Gets the inertia matrix of the product.
    /// </summary>
    public double[] GetInertia()
    {
        return GetInertia(InertiaLength);
    }

    /// <summary>
    /// Gets the inertia matrix of the product.
    /// </summary>
    /// <param name="length">
    /// The number of values the matrix holds. CATIA writes into the
    /// array, so the length has to match what CATIA expects.
    /// </param>
    public double[] GetInertia(int length)
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetInertia(ref buffer),
            length);
    }
}
