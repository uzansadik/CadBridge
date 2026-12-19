using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parts;

/// <summary>
/// Represents a shape of a body.
/// </summary>
public class Shape : CatiaObject
{
    internal Shape(
        ComSession session,
        IComShape com)
        : base(session, com, nameof(IComShape))
    {
    }

    internal Shape(
        ComSession session,
        object com,
        string name)
        : base(session, com, name)
    {
    }
}

/// <summary>
/// A solid shape of a body.
/// </summary>
public sealed class Solid : Shape
{
    internal Solid(
        ComSession session,
        IComSolid com)
        : base(session, com, nameof(IComSolid))
    {
    }

    private IComSolid Com => View<IComSolid>();

    /// <summary>
    /// Gets the geometric element the solid was created from.
    /// </summary>
    public CatiaObject? SourceElement
    {
        get
        {
            var source = Com.SourceElement;

            return source is IComAnyObject any
                ? new AnyObject(Session, any)
                : null;
        }
    }

    /// <summary>
    /// Gets the product the solid belongs to.
    /// </summary>
    public CatiaObject? SourceProduct
    {
        get
        {
            var product = Com.SourceProduct;

            return product is IComAnyObject any
                ? new AnyObject(Session, any)
                : null;
        }
    }
}

/// <summary>
/// A shape that was built from other shapes.
/// </summary>
public sealed class ShapeInstance : Shape
{
    internal ShapeInstance(
        ComSession session,
        IComShapeInstance com)
        : base(session, com, nameof(IComShapeInstance))
    {
    }

    private IComShapeInstance Com => View<IComShapeInstance>();

    /// <summary>
    /// Gets the number of input shapes.
    /// </summary>
    public int InputsCount => Com.InputsCount;

    /// <summary>
    /// Gets the number of output shapes.
    /// </summary>
    public int OutputsCount => Com.OutputsCount;

    /// <summary>
    /// Gets the number of parameters.
    /// </summary>
    public int ParametersCount => Com.ParametersCount;

    /// <summary>
    /// Gets an input shape by its zero-based position.
    /// </summary>
    /// <param name="position">The zero-based position.</param>
    public CatiaObject? GetInput(int position)
    {
        var input = Com.GetInputFromPosition(position);

        return input is IComAnyObject any
            ? new AnyObject(Session, any)
            : null;
    }
}
