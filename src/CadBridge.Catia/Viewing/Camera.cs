using System.Runtime.CompilerServices;
using CadBridge.Catia.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Viewing;

/// <summary>
/// Represents a camera of a CATIA document.
/// </summary>
public sealed class Camera : CatiaObject
{
    internal Camera(
        ComSession session,
        IComCamera com)
        : base(session, com, nameof(IComCamera))
    {
    }

    private IComCamera Com => View<IComCamera>();

    /// <summary>
    /// Gets the type of the camera.
    /// </summary>
    public CameraType Type => (CameraType)Com.Type;
}

/// <summary>
/// Represents the collection of cameras of a document.
/// </summary>
public sealed class CameraCollection : CatiaCollection<Camera>
{
    internal CameraCollection(
        ComSession session,
        IComCameras com)
        : base(session, com, nameof(IComCameras))
    {
    }

    private IComCameras Com => View<IComCameras>();

    /// <summary>
    /// Gets a camera by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public override Camera Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new Camera(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a camera by its one-based CATIA index.
    /// </summary>
    [IndexerName("CameraAt")]
    public Camera this[int index] => Item(index);

    /// <summary>
    /// Removes a camera from the document.
    /// </summary>
    /// <param name="index">The one-based index of the camera.</param>
    public void Remove(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        Com.Remove(ref value);
    }
}
