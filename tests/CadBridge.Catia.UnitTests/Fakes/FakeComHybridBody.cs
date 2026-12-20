using System.Runtime.InteropServices;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for a hybrid body of a part.
/// </summary>
internal sealed class FakeComHybridBody : IComHybridBody
{
    public string Name { get; set; } = "Geometrical Set.1";

    public IComGeometricElements GeometricElements =>
        throw new NotSupportedException();

    public IComHybridShapes HybridShapes =>
        throw new NotSupportedException();

    public IComBodies Bodies => throw new NotSupportedException();

    public IComHybridBodies HybridBodies =>
        throw new NotSupportedException();

    public IComSketches HybridSketches => new FakeComSketches();
}

/// <summary>
/// A managed stand in for the sketches of a hybrid body.
/// </summary>
internal sealed class FakeComSketches : IComSketches, IComCollection
{
    private readonly List<IComSketch> _items = new()
    {
        new FakeComSketch(),
    };

    public int Count => _items.Count;

    public string Name => "Sketches";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public IComSketch Item(ref object index) => _items[0];

    public IComBoundary GetBoundary(ref string label) =>
        new FakeComPlanarFace(label);
}

/// <summary>
/// A managed stand in for a sketch.
/// </summary>
internal sealed class FakeComSketch : IComSketch, IComAnyObject
{
    public string Name { get; set; } = "Sketch.1";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public IComGeometricElements GeometricElements =>
        throw new NotSupportedException();

    public IComConstraints Constraints =>
        throw new NotSupportedException();

    public IComFactory2D Factory2D =>
        throw new NotSupportedException();

    public void GetAbsoluteAxisData(
        [In, Out, MarshalAs(
            UnmanagedType.SafeArray,
            SafeArraySubType = VarEnum.VT_VARIANT)]
        ref object[] axisData)
    {
    }

    public void Evaluate()
    {
    }
}
