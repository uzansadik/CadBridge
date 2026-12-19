using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a CATIA part.
/// </summary>
public sealed class Part : CatiaObject
{
    internal Part(
        ComSession session,
        IComPart com)
        : base(session, com, nameof(IComPart))
    {
    }

    private IComPart Com => View<IComPart>();

    /// <summary>
    /// Gets the bodies of the part.
    /// </summary>
    public BodyCollection Bodies =>
        new BodyCollection(Session, Com.Bodies);

    /// <summary>
    /// Gets or sets the main body of the part.
    /// </summary>
    public Body MainBody
    {
        get => new Body(Session, Com.MainBody);
        set => Com.MainBody = value.ComObject;
    }

    /// <summary>
    /// Updates the part.
    /// </summary>
    public void Update()
    {
        Com.Update();
    }
}
