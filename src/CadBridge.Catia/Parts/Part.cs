using System.Runtime.InteropServices;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;
using CadBridge.Catia.Parameters;
using CadBridge.Catia.Relations;
using CadBridge.Catia.Sketches;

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
    /// Gets the hybrid bodies of the part.
    /// </summary>
    public HybridBodyCollection HybridBodies =>
        new HybridBodyCollection(Session, Com.HybridBodies);

    /// <summary>
    /// Gets the geometric elements of the part, such as points,
    /// axes and planes.
    /// </summary>
    public GeometricElementCollection GeometricElements =>
        new GeometricElementCollection(
            Session,
            Com.GeometricElements);

    /// <summary>
    /// Gets the axis systems of the part.
    /// </summary>
    public AxisSystemCollection AxisSystems =>
        new AxisSystemCollection(Session, Com.AxisSystems);

    /// <summary>
    /// Gets the origin elements of the part, the three base planes.
    /// </summary>
    public OriginElements OriginElements =>
        new OriginElements(Session, Com.OriginElements);

    /// <summary>
    /// Gets the parameters of the part.
    /// </summary>
    public ParameterCollection Parameters =>
        new ParameterCollection(Session, Com.Parameters);

    /// <summary>
    /// Gets the relations of the part, such as formulas and checks.
    /// </summary>
    public RelationCollection Relations =>
        new RelationCollection(Session, Com.Relations);

    /// <summary>
    /// Gets the constraints of the part.
    /// </summary>
    public ConstraintCollection Constraints =>
        new ConstraintCollection(Session, Com.Constraints);

    /// <summary>
    /// Gets the density of the part.
    /// </summary>
    public double Density => Com.Density;

    /// <summary>
    /// Gets or sets the main body of the part.
    /// </summary>
    public Body MainBody
    {
        get => new Body(Session, Com.MainBody);
        set => Com.MainBody = value.ComObject;
    }

    /// <summary>
    /// Finds an object of the part by its name.
    /// </summary>
    /// <param name="name">The name of the object.</param>
    /// <returns>
    /// The object, or null when the part has no object with that name.
    /// The concrete type of the object is not known here. Look the
    /// object up in the typed collections when its type matters.
    /// </returns>
    public CatiaObject? FindObjectByName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        string value = name;

        var found = Com.FindObjectByName(ref value);

        if (found is null)
        {
            return null;
        }

        if (found is not IComAnyObject any)
        {
            throw new InvalidOperationException(
                "The found object is not a CATIA object.");
        }

        return new AnyObject(Session, any);
    }

    /// <summary>
    /// Gets the part services of the part.
    /// The services give access to the topology of the shapes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Known issue on CATIA V5 B32: the service call fails with
    /// <c>RPC_E_SERVERFAULT</c>. See <see cref="PartServices"/>.
    /// </para>
    /// <para>
    /// The type libraries do not expose the service through a member
    /// of the application, the document or the part. The generic named
    /// accessor of <c>AnyObject</c> is tried first. The bodies
    /// collection is the fallback: it answers a query for the part
    /// services interface, but the interface alone does not prove
    /// that the object is the service.
    /// </para>
    /// <para>
    /// The topology of a shape is reachable without this service. The
    /// <c>GetBoundary</c> member of a shape or a sketch collection
    /// returns a boundary by its label. See
    /// <see cref="Parts.ShapeCollection.GetBoundary"/>.
    /// </para>
    /// </remarks>
    public PartServices PartServices
    {
        get
        {
            var services = FindPartServices();

            if (services is null)
            {
                throw new InvalidOperationException(
                    "The part does not provide the part services.");
            }

            return new PartServices(Session, services);
        }
    }

    private IComPartServices? FindPartServices()
    {
        string name = "PartServices";

        foreach (object owner in new[] { RawCom, (object)Com.Bodies })
        {
            if (owner is not IComAnyObject any)
            {
                continue;
            }

            object named;

            try
            {
                named = any.GetItem(ref name);
            }
            catch (COMException)
            {
                continue;
            }

            if (named is IComPartServices services)
            {
                return services;
            }
        }

        return Com.Bodies as IComPartServices;
    }

    /// <summary>
    /// Gets the factory that creates the PartDesign features.
    /// </summary>
    public ShapeFactory? ShapeFactory
    {
        get
        {
            var factory = Com.ShapeFactory;

            return factory is IComShapeFactory typed
                ? new ShapeFactory(Session, typed)
                : null;
        }
    }

    /// <summary>
    /// Updates the part.
    /// </summary>
    public void Update()
    {
        Com.Update();
    }
}
