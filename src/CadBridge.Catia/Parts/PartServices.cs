using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// The dimension of the sub elements that the part services return.
/// </summary>
public enum SubElementDimension
{
    /// <summary>The vertices of the element.</summary>
    Vertex = 0,

    /// <summary>The edges of the element.</summary>
    Edge = 1,

    /// <summary>The faces of the element.</summary>
    Face = 2,
}

/// <summary>
/// Gives access to the topology of the shapes of a part.
/// </summary>
/// <remarks>
/// <para>
/// The service is a CATIA extension of the part. It is reached with
/// the generic named accessor of <c>AnyObject</c> and the name
/// <c>CATPartServices</c>, which is the route the CATIA
/// documentation uses.
/// </para>
/// <para>
/// Every returned item is a <see cref="Reference"/>. Its
/// <see cref="Reference.DisplayName"/> carries the generic naming
/// label of the boundary, for example "Face of Pad.1".
/// </para>
/// <para>
/// The method works with a body and with a shape. Both report the
/// same counts on CATIA V5 B32.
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
    /// Gets the underlying COM object of the service.
    /// </summary>
    internal object RawCom => _reference.Value;

    /// <summary>
    /// Gets the sub elements of a shape or a body.
    /// </summary>
    /// <param name="element">The shape or the body to inspect.</param>
    /// <param name="dimension">
    /// The dimension of the sub elements. Zero returns the vertices,
    /// one the edges and two the faces.
    /// </param>
    /// <param name="duplicates">
    /// Whether duplicated sub elements are returned. When it is
    /// false, CATIA removes the elements that share a label and a
    /// selecting feature.
    /// </param>
    public ReferenceCollection GetSubElements(
        CatiaObject element,
        int dimension,
        bool duplicates = false)
    {
        ArgumentNullException.ThrowIfNull(element);

        var created = Com.GetSubElements(
            element.RawCom,
            dimension,
            duplicates);

        if (created is not IComCollection references)
        {
            throw new InvalidOperationException(
                "CATIA did not return the collection of sub elements.");
        }

        return new ReferenceCollection(_session, references);
    }

    /// <summary>
    /// Gets the sub elements of a shape or a body that are the
    /// closest to another shape or body.
    /// </summary>
    /// <param name="element">The shape or the body to inspect.</param>
    /// <param name="dimension">
    /// The dimension of the sub elements. Zero returns the vertices,
    /// one the edges and two the faces.
    /// </param>
    /// <param name="nearElement">The shape or the body to measure from.</param>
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

        var created = Com.GetNearSubElements(
            element.RawCom,
            dimension,
            nearElement.RawCom,
            duplicates);

        if (created is not IComCollection references)
        {
            throw new InvalidOperationException(
                "CATIA did not return the collection of sub elements.");
        }

        return new ReferenceCollection(_session, references);
    }

    /// <summary>
    /// Gets the sub elements of a shape or a body.
    /// </summary>
    /// <param name="element">The shape or the body to inspect.</param>
    /// <param name="dimension">The dimension of the sub elements.</param>
    /// <param name="duplicates">
    /// Whether duplicated sub elements are returned.
    /// </param>
    public ReferenceCollection GetSubElements(
        CatiaObject element,
        SubElementDimension dimension,
        bool duplicates = false)
    {
        return GetSubElements(element, (int)dimension, duplicates);
    }

    /// <summary>
    /// Gets the sub elements of a shape or a body that are the
    /// closest to another shape or body.
    /// </summary>
    /// <param name="element">The shape or the body to inspect.</param>
    /// <param name="dimension">The dimension of the sub elements.</param>
    /// <param name="nearElement">The shape or the body to measure from.</param>
    /// <param name="duplicates">
    /// Whether duplicated sub elements are returned.
    /// </param>
    public ReferenceCollection GetNearSubElements(
        CatiaObject element,
        SubElementDimension dimension,
        CatiaObject nearElement,
        bool duplicates = false)
    {
        return GetNearSubElements(
            element,
            (int)dimension,
            nearElement,
            duplicates);
    }
}
