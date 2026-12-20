using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for the shape collection of a body.
/// </summary>
internal sealed class FakeComShapes : IComShapes, IComCollection
{
    public int Count => 1;

    public string Name => "Shapes";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public IComShape Item(ref object index) =>
        throw new NotSupportedException();

    public IComBoundary GetBoundary(ref string label) =>
        new FakeComPlanarFace(label);
}

/// <summary>
/// A managed stand in for the hybrid shapes of a hybrid body.
/// </summary>
internal sealed class FakeComHybridShapes : IComHybridShapes, IComCollection
{
    public int Count => 1;

    public string Name => "Hybrid shapes";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public IComHybridShape Item(ref object index) =>
        throw new NotSupportedException();

    public IComBoundary GetBoundary(ref string label) =>
        new FakeComPlanarFace(label);
}

/// <summary>
/// A managed stand in for a planar face of a shape.
/// </summary>
internal sealed class FakeComPlanarFace :
    IComBoundary,
    IComFace,
    IComPlanarFace,
    IComReference
{
    internal FakeComPlanarFace(string displayName = "Face1")
    {
        DisplayName = displayName;
    }

    public string DisplayName { get; }

    public IComReference ComposeWith(IComReference reference) => this;

    public void GetOrigin(ref object[] origin)
    {
        origin[0] = 10.0;
        origin[1] = 20.0;
        origin[2] = 30.0;
    }

    public void GetFirstAxis(ref object[] axis)
    {
        axis[0] = 1.0;
        axis[1] = 0.0;
        axis[2] = 0.0;
    }

    public void GetSecondAxis(ref object[] axis)
    {
        axis[0] = 0.0;
        axis[1] = 1.0;
        axis[2] = 0.0;
    }
}
