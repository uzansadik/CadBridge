using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Gives access to the topology of the shapes of a part.
/// </summary>
/// <remarks>
/// <para>
/// Known issue on CATIA V5 B32: the call fails with
/// <c>RPC_E_SERVERFAULT</c>. The service object could not be obtained
/// yet. The project state records every route that was tried.
/// </para>
/// <para>
/// CATIA does not expose this service through a member of the
/// application, the document or the part, and the service cannot be
/// created on its own. The services are therefore taken from the
/// bodies collection of the part.
/// </para>
/// </remarks>
public sealed class PartServices
{
    private readonly ComSession _session;

    private readonly ComReference _reference;

    internal PartServices(
        ComSession session,
        IComPartServices com)
    {
        _session = session;
        _reference = session.Track(com, nameof(IComPartServices));
    }

    private IComPartServices Com =>
        (IComPartServices)_reference.Value;

    /// <summary>
    /// Gets the sub elements of a shape.
    /// </summary>
    /// <param name="element">The shape to inspect.</param>
    /// <param name="dimension">
    /// The dimension of the sub elements. One returns the faces,
    /// two the edges and three the vertices of a solid.
    /// </param>
    /// <param name="duplicates">
    /// Whether duplicated sub elements are returned.
    /// </param>
    public ReferenceCollection GetSubElements(
        CatiaObject element,
        int dimension,
        bool duplicates = false)
    {
        ArgumentNullException.ThrowIfNull(element);

        var references = Com.GetSubElements(
            ToAnyObject(element),
            dimension,
            duplicates);

        return new ReferenceCollection(_session, references);
    }

    /// <summary>
    /// Gets the sub elements of a shape that are near another shape.
    /// </summary>
    /// <param name="element">The shape to inspect.</param>
    /// <param name="dimension">
    /// The dimension of the sub elements.
    /// </param>
    /// <param name="nearElement">The shape to measure the distance from.</param>
    /// <param name="duplicates">
    /// Whether duplicated sub elements are returned.
    /// </param>
    public ReferenceCollection GetNearSubElements(
        CatiaObject element,
        int dimension,
        CatiaObject nearElement,
        bool duplicates = false)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(nearElement);

        var references = Com.GetNearSubElements(
            ToAnyObject(element),
            dimension,
            ToAnyObject(nearElement),
            duplicates);

        return new ReferenceCollection(_session, references);
    }

    private static IComAnyObject ToAnyObject(CatiaObject element)
    {
        if (element.RawCom is IComAnyObject any)
        {
            return any;
        }

        throw new InvalidOperationException(
            "The object is not a CATIA object.");
    }
}
