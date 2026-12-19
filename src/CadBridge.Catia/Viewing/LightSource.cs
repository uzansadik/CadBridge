using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// Represents a light source of a three dimensional viewer.
/// </summary>
public sealed class LightSource : CatiaObject
{
    internal LightSource(
        ComSession session,
        IComLightSource com)
        : base(session, com, nameof(IComLightSource))
    {
    }

    private IComLightSource Com => View<IComLightSource>();

    /// <summary>
    /// Gets the direction of the light source.
    /// The array holds the three coordinates X, Y and Z.
    /// </summary>
    public double[] GetDirection()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetDirection(ref buffer),
            SafeArray.CoordinateLength);
    }

    /// <summary>
    /// Sets the direction of the light source.
    /// </summary>
    /// <param name="direction">The three coordinates X, Y and Z.</param>
    public void PutDirection(double[] direction)
    {
        ArgumentNullException.ThrowIfNull(direction);

        var buffer = new object[direction.Length];

        for (int index = 0; index < direction.Length; index++)
        {
            buffer[index] = direction[index];
        }

        Com.PutDirection(ref buffer);
    }
}

/// <summary>
/// Represents the collection of light sources of a three dimensional viewer.
/// </summary>
public sealed class LightSourceCollection : CatiaCollection<LightSource>
{
    internal LightSourceCollection(
        ComSession session,
        IComLightSources com)
        : base(session, com, nameof(IComLightSources))
    {
    }

    private IComLightSources Com => View<IComLightSources>();

    /// <summary>
    /// Gets a light source by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override LightSource Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        return new LightSource(Session, Com.Item(index));
    }

    /// <summary>
    /// Gets a light source by its one-based CATIA index.
    /// </summary>
    [IndexerName("LightSourceAt")]
    public LightSource this[int index] => Item(index);

    /// <summary>
    /// Adds a light source to the viewer.
    /// </summary>
    /// <returns>The new light source.</returns>
    public LightSource Add()
    {
        return new LightSource(Session, Com.Add());
    }

    /// <summary>
    /// Removes a light source from the viewer.
    /// </summary>
    /// <param name="index">The one-based index of the light source.</param>
    public void Remove(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        Com.Remove(index);
    }
}
