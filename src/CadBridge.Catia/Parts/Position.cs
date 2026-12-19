using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents the move of an object in space.
/// </summary>
public sealed class Move : CatiaObject
{
    internal Move(
        ComSession session,
        IComMove com)
        : base(session, com, nameof(IComMove))
    {
    }

    private IComMove Com => View<IComMove>();

    /// <summary>
    /// Gets the object the move applies to.
    /// </summary>
    public Move? MovableObject
    {
        get
        {
            var movable = Com.MovableObject;

            return movable is null
                ? null
                : new Move(Session, movable);
        }
    }

    /// <summary>
    /// Applies a transformation.
    /// </summary>
    /// <param name="transformation">
    /// The transformation values. CATIA expects the twelve values of
    /// a three by four transformation matrix.
    /// </param>
    public void Apply(double[] transformation)
    {
        ArgumentNullException.ThrowIfNull(transformation);

        var buffer = new object[transformation.Length];

        for (int index = 0; index < transformation.Length; index++)
        {
            buffer[index] = transformation[index];
        }

        Com.Apply(ref buffer);
    }
}

/// <summary>
/// Represents the position of an object in space.
/// </summary>
public sealed class Position : CatiaObject
{
    /// <summary>
    /// The number of values in a CATIA transformation matrix.
    /// </summary>
    public const int ComponentCount = 12;

    internal Position(
        ComSession session,
        IComPosition com)
        : base(session, com, nameof(IComPosition))
    {
    }

    private IComPosition Com => View<IComPosition>();

    /// <summary>
    /// Gets the transformation matrix of the position.
    /// The array holds the twelve values of a three by four matrix.
    /// </summary>
    public double[] GetComponents()
    {
        return SafeArray.Read(
            (ref object[] buffer) => Com.GetComponents(ref buffer),
            ComponentCount);
    }

    /// <summary>
    /// Sets the transformation matrix of the position.
    /// </summary>
    /// <param name="components">
    /// The twelve values of a three by four matrix.
    /// </param>
    public void SetComponents(double[] components)
    {
        ArgumentNullException.ThrowIfNull(components);

        var buffer = new object[components.Length];

        for (int index = 0; index < components.Length; index++)
        {
            buffer[index] = components[index];
        }

        Com.SetComponents(ref buffer);
    }
}
