using System.Reflection;
using System.Runtime.InteropServices;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.ConsoleSample.Diagnostics;

/// <summary>
/// Checks whether a live COM object answers to a member that is not
/// listed in the type library. CATIA exposes some services only
/// through late binding, and the type libraries do not tell.
/// </summary>
internal static class DispatchProbe
{
    internal static void Run(string memberName)
    {
        var application = ComRuntime.GetActiveObject<IComApplication>(
            "CATIA.Application");

        Console.WriteLine($"Probing '{memberName}'");

        Probe("Application", application);

        IComDocument? document = null;

        try
        {
            document = application.ActiveDocument;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Active document: {ex.Message}");
        }

        if (document is not null)
        {
            Probe("ActiveDocument", document);
        }

        foreach (var candidate in EnumerateDocuments(application))
        {
            if (candidate is not IComPartDocument partDocument)
            {
                continue;
            }

            Probe("Part", partDocument.Part);

            break;
        }

        foreach (var candidate in new[] { "PartServices", "PartService" })
        {
            var found = FindMember(application, candidate);

            Console.WriteLine(
                $"Application.{candidate}: " +
                (found is null ? "not found" : "found"));
        }

        ProbeClass();

        ProbeCustomerFactory(application);

        foreach (string name in new[] { "PartServices", "PartService" })
        {
            try
            {
                string value = name;

                var found = ((IComAnyObject)application).GetItem(ref value);

                Console.WriteLine(
                    $"Application.GetItem('{name}') -> " +
                    (found is null ? "null" : "an object"));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Application.GetItem('{name}') -> " +
                    (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }

    /// <summary>
    /// Checks whether the part services class id is registered.
    /// The class id is the interface id of the PartServices interface,
    /// because a coclass and its interface share it in a type library.
    /// </summary>
    private static void ProbeClass()
    {
        var classId = new Guid(
            "116B88F3-C75A-4DEB-88E8-3E3B8FDFA215");

        var type = Type.GetTypeFromCLSID(classId, throwOnError: false);

        Console.WriteLine(
            $"CLSID {classId} registered: {type is not null}");
    }

    /// <summary>
    /// Calls every readable member of a part and checks whether one
    /// of them hands out the part services.
    /// </summary>
    private static void ProbeCustomerFactory(
        IComApplication application)
    {
        foreach (var document in EnumerateDocuments(application))
        {
            if (document is not IComPartDocument partDocument)
            {
                continue;
            }

            var part = partDocument.Part;

            foreach (string form in new[]
            {
                "{116B88F3-C75A-4DEB-88E8-3E3B8FDFA215}",
                "116B88F3-C75A-4DEB-88E8-3E3B8FDFA215",
            })
            {
                try
                {
                    string value = form;

                    var factory = part.GetCustomerFactory(ref value);

                    Console.WriteLine(
                        $"GetCustomerFactory('{form}') -> " +
                        (factory is null ? "null" : "an object"));

                    if (factory is IComPartServices)
                    {
                        Console.WriteLine("  it is the part services");
                    }
                }
                catch (COMException ex)
                {
                    Console.WriteLine(
                        $"GetCustomerFactory('{form}') -> {ex.Message}");
                }
            }

            ProbePartMembers(part);

            ProbeSubElements(partDocument);

            break;
        }
    }

    /// <summary>
    /// Calls the part services on the bodies collection and reads the
    /// sub elements of the first shape.
    /// </summary>
    private static void ProbeSubElements(IComPartDocument partDocument)
    {
        var part = partDocument.Part;

        var bodies = part.Bodies;

        if (bodies is not IComPartServices services)
        {
            Console.WriteLine(
                "  Bodies does not implement the part services");

            return;
        }

        object index = 1;

        var shape = bodies.Item(ref index);

        foreach (int dimension in new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 })
        {
            try
            {
                var elements = services.GetSubElements(
                    shape,
                    dimension,
                    false);

                if (elements is not IComReferences references)
                {
                    Console.WriteLine(
                        $"  Dimension {dimension}: not a reference collection");

                    continue;
                }

                Console.WriteLine(
                    $"  Dimension {dimension}: {references.Count} elements");

                for (int i = 1; i <= references.Count; i++)
                {
                    object position = i;

                    Console.WriteLine(
                        $"    {references.Item(ref position).DisplayName}");
                }
            }
            catch (COMException ex)
            {
                Console.WriteLine(
                    $"  Dimension {dimension} failed: " +
                    $"{ex.HResult:X8} {ex.Message}");
            }
        }

        ProbeLateBound(bodies, shape);

        ProbeForSubElements(shape);

        var body = part.MainBody;

        ProbeForSubElements(body);
    }

    /// <summary>
    /// Calls the same method through late binding. The runtime builds
    /// the variants itself, so this separates a wrong contract from
    /// wrong arguments.
    /// </summary>
    private static void ProbeLateBound(object services, object shape)
    {
        try
        {
            var result = services.GetType().InvokeMember(
                "GetSubElements",
                BindingFlags.InvokeMethod,
                null,
                services,
                new object[] { shape, 1, false });

            Console.WriteLine(
                $"  Late bound result: {result?.GetType().Name}");

            if (result is IComReferences references)
            {
                Console.WriteLine($"  Count: {references.Count}");
            }
        }
        catch (TargetInvocationException ex)
        {
            Console.WriteLine(
                $"  Late bound failed: " +
                (ex.InnerException?.Message ?? ex.Message));
        }
    }

    /// <summary>
    /// Reads every readable member of the part and looks for the part
    /// services in the result.
    /// </summary>
    private static void ProbePartMembers(IComPart part)
    {
        string[] members =
        {
            "MainBody",
            "InWorkObject",
            "Bodies",
            "HybridBodies",
            "ShapeFactory",
            "HybridShapeFactory",
            "SheetMetalFactory",
            "SheetMetalParameters",
            "GeometricElements",
            "Constraints",
            "Relations",
            "Parameters",
            "AnnotationSets",
            "UserSurfaces",
            "AxisSystems",
            "OriginElements",
            "Density",
            "OrderedGeometricalSets",
        };

        foreach (string member in members)
        {
            object? value;

            try
            {
                value = part.GetType().InvokeMember(
                    member,
                    BindingFlags.GetProperty,
                    null,
                    part,
                    null);
            }
            catch (Exception)
            {
                Console.WriteLine($"  {member} -> failed");

                continue;
            }

            bool isServices = value is IComPartServices;

            Console.WriteLine(
                $"  {member} -> " +
                (value is null
                    ? "null"
                    : isServices
                        ? "THE PART SERVICES"
                        : value.GetType().Name));

            ProbeForSubElements(value);
        }
    }

    /// <summary>
    /// CATIA implements every interface of every type library in one
    /// class, so a successful query interface proves nothing. The only
    /// reliable sign is that the object answers to the member name.
    /// </summary>
    private static void ProbeForSubElements(object? value)
    {
        if (value is null)
        {
            return;
        }

        try
        {
            value.GetType().InvokeMember(
                "GetSubElements",
                BindingFlags.InvokeMethod,
                null,
                value,
                new object[] { 1, 1, false });

            Console.WriteLine("    ANSWERS TO GetSubElements");
        }
        catch (TargetInvocationException ex)
        {
            string message = ex.InnerException?.Message ?? ex.Message;

            if (!message.Contains("80020006") &&
                !message.Contains("Bilinmeyen ad"))
            {
                Console.WriteLine(
                    $"    resolves GetSubElements: {message}");
            }
        }
        catch (COMException ex)
        {
            if (ex.HResult != unchecked((int)0x80020006))
            {
                Console.WriteLine(
                    $"    resolves GetSubElements: " +
                    $"{ex.HResult:X8} {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Walks the documents of the application through the raw
    /// collection interface.
    /// </summary>
    private static IEnumerable<IComDocument> EnumerateDocuments(
        IComApplication application)
    {
        var documents = application.Documents;

        if (documents is not IComCollection collection)
        {
            yield break;
        }

        int count = collection.Count;

        for (int index = 1; index <= count; index++)
        {
            object value = index;

            yield return documents.Item(ref value);
        }
    }

    private static void Probe(string label, object comObject)
    {
        var found = FindMember(comObject, "PartServices");

        Console.WriteLine(
            $"  {label}.PartServices: " +
            (found is null ? "not found" : "found"));

        if (found is not null)
        {
            Console.WriteLine(
                $"    type: {found.GetType().FullName}");
        }
    }

    /// <summary>
    /// Reads a property through late binding. It returns null when the
    /// object does not answer to that name.
    /// </summary>
    private static object? FindMember(object comObject, string name)
    {
        try
        {
            return comObject.GetType().InvokeMember(
                name,
                BindingFlags.GetProperty,
                null,
                comObject,
                null);
        }
        catch (TargetInvocationException ex)
        {
            Console.WriteLine(
                $"    {name} -> " +
                (ex.InnerException?.Message ?? ex.Message));

            return null;
        }
        catch (COMException ex)
        {
            Console.WriteLine($"    {name} -> {ex.Message}");

            return null;
        }
    }
}
