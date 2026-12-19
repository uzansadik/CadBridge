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
    /// Creates a reference to a named element of the part.
    /// </summary>
    /// <param name="label">The label of the element.</param>
    /// <returns>
    /// The reference, or null when CATIA did not create one.
    /// </returns>
    public Reference? CreateReferenceFromName(string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);

        string value = label;

        var created = Com.CreateReferenceFromName(ref value);

        return created is IComReference reference
            ? new Reference(Session, reference)
            : null;
    }

    /// <summary>
    /// Creates a reference to a geometric element of the part.
    /// </summary>
    /// <param name="element">The geometric element.</param>
    /// <returns>
    /// The reference, or null when CATIA did not create one.
    /// </returns>
    public Reference? CreateReferenceFromGeometry(CatiaObject element)
    {
        ArgumentNullException.ThrowIfNull(element);

        var created = Com.CreateReferenceFromGeometry(element.RawCom);

        return created is IComReference reference
            ? new Reference(Session, reference)
            : null;
    }

    /// <summary>
    /// Creates a reference to an object of the part.
    /// </summary>
    /// <param name="element">The object.</param>
    /// <returns>
    /// The reference, or null when CATIA did not create one.
    /// </returns>
    public Reference? CreateReferenceFromObject(CatiaObject element)
    {
        ArgumentNullException.ThrowIfNull(element);

        var created = Com.CreateReferenceFromObject(element.RawCom);

        return created is IComReference reference
            ? new Reference(Session, reference)
            : null;
    }

    /// <summary>
    /// Creates a reference to a boundary of a shape from its name.
    /// </summary>
    /// <param name="label">
    /// The name of the boundary, for example <c>Face1</c>.
    /// </param>
    /// <param name="context">The object the boundary belongs to.</param>
    /// <returns>
    /// The reference, or null when CATIA did not create one.
    /// </returns>
    public Reference? CreateReferenceFromBRepName(
        string label,
        CatiaObject context)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentNullException.ThrowIfNull(context);

        string value = label;

        var created = Com.CreateReferenceFromBRepName(
            ref value,
            context.RawCom);

        return created is IComReference reference
            ? new Reference(Session, reference)
            : null;
    }

    /// <summary>
    /// Gets a customer factory of the part by its interface identifier.
    /// </summary>
    /// <param name="factoryIid">
    /// The identifier of the factory interface, for example
    /// <c>{116B88F3-C75A-4DEB-88E8-3E3B8FDFA215}</c>.
    /// </param>
    /// <returns>
    /// The factory, or null when CATIA did not return one.
    /// </returns>
    public CatiaObject? GetCustomerFactory(string factoryIid)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(factoryIid);

        string value = factoryIid;

        var factory = Com.GetCustomerFactory(ref value);

        return factory is IComAnyObject any
            ? new AnyObject(Session, any)
            : null;
    }

    /// <summary>
    /// Gets the part services of the part.
    /// The services give access to the topology of the shapes.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The service is not exposed through a member of the type
    /// library. CATIA's own documentation reaches it through the
    /// generic named accessor of <c>AnyObject</c> with the name
    /// <c>CATPartServices</c>.
    /// </para>
    /// <para>
    /// The bodies collection answers a query for the part services
    /// interface. It is only the fallback: the interface alone does
    /// not prove that the object is the service.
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
        string name = "CATPartServices";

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
            catch (NotImplementedException)
            {
                // CATIA reports an unknown name this way.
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
