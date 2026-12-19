using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Sketches;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Creates the PartDesign features of a part.
/// </summary>
/// <remarks>
/// The CATIA shape factory holds more than eighty features. This
/// wrapper covers the ones that are built from a sketch or from a
/// reference. The created feature is returned as a
/// <see cref="PartDesignFeature"/>, because every feature type needs
/// its own contract.
/// </remarks>
public sealed class ShapeFactory : CatiaObject
{
    internal ShapeFactory(
        ComSession session,
        IComShapeFactory com)
        : base(session, com, nameof(IComShapeFactory))
    {
    }

    private IComShapeFactory Com => View<IComShapeFactory>();

    /// <summary>
    /// Creates a pad from a sketch.
    /// </summary>
    /// <param name="sketch">The profile sketch.</param>
    /// <param name="height">The height of the pad.</param>
    public PartDesignFeature AddNewPad(Sketch sketch, double height)
    {
        ArgumentNullException.ThrowIfNull(sketch);

        return Wrap(Com.AddNewPad(sketch.ComObject, height));
    }

    /// <summary>
    /// Creates a pocket from a sketch.
    /// </summary>
    /// <param name="sketch">The profile sketch.</param>
    /// <param name="height">The depth of the pocket.</param>
    public PartDesignFeature AddNewPocket(Sketch sketch, double height)
    {
        ArgumentNullException.ThrowIfNull(sketch);

        return Wrap(Com.AddNewPocket(sketch.ComObject, height));
    }

    /// <summary>
    /// Creates a pad from a closed profile element.
    /// </summary>
    /// <param name="profile">The profile element.</param>
    /// <param name="height">The height of the pad.</param>
    public PartDesignFeature AddNewPadFromRef(
        Reference profile,
        double height)
    {
        ArgumentNullException.ThrowIfNull(profile);

        return Wrap(Com.AddNewPadFromRef(profile.ComObject, height));
    }

    /// <summary>
    /// Creates a pocket from a closed profile element.
    /// </summary>
    /// <param name="profile">The profile element.</param>
    /// <param name="height">The depth of the pocket.</param>
    public PartDesignFeature AddNewPocketFromRef(
        Reference profile,
        double height)
    {
        ArgumentNullException.ThrowIfNull(profile);

        return Wrap(Com.AddNewPocketFromRef(profile.ComObject, height));
    }

    private PartDesignFeature Wrap(object feature)
    {
        return feature is IComAnyObject any
            ? new PartDesignFeature(Session, any)
            : throw new InvalidOperationException(
                "The created feature is not a CATIA object.");
    }
}

/// <summary>
/// Represents a feature that was created by the shape factory.
/// The concrete feature type is not known here.
/// </summary>
public sealed class PartDesignFeature : CatiaObject
{
    internal PartDesignFeature(
        ComSession session,
        IComAnyObject com)
        : base(session, com, nameof(PartDesignFeature))
    {
    }
}
