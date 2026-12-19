using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for a three dimensional CATIA viewer.
/// It implements the viewer interfaces in managed code, so the
/// wrappers can be exercised without CATIA.
/// </summary>
internal sealed class FakeComViewer3D : IComViewer, IComViewer3D
{
    internal FakeComViewer3D()
    {
        Viewpoint = new FakeComViewpoint3D();

        Lights = new FakeComLightSources();
    }

    internal FakeComViewpoint3D Viewpoint { get; set; }

    internal FakeComLightSources Lights { get; }

    internal double[]? LastTranslation { get; private set; }

    internal double[]? LastRotationAxis { get; private set; }

    internal double LastRotationAngle { get; private set; }

    public bool FullScreen { get; set; }

    public void GetBackgroundColor(ref object[] color)
    {
    }

    public void PutBackgroundColor(ref object[] color)
    {
    }

    public int Width => 640;

    public int Height => 480;

    public void Update()
    {
    }

    public void Reframe()
    {
    }

    public void ZoomIn()
    {
    }

    public void ZoomOut()
    {
    }

    public void CaptureToFile(int format, ref string file)
    {
    }

    public IComCamera NewCamera() => new FakeComCamera();

    public void Activate()
    {
    }

    public IComViewpoint3D Viewpoint3D
    {
        get => Viewpoint;

        set => Viewpoint = (FakeComViewpoint3D)value;
    }

    public void Translate(ref object[] vector)
    {
        LastTranslation = ToArray(vector);
    }

    public void Rotate(ref object[] axis, double angle)
    {
        LastRotationAxis = ToArray(axis);

        LastRotationAngle = angle;
    }

    public IComLightSources LightSources => Lights;

    public double LightingIntensity { get; set; } = 1.0;

    public int LightingMode { get; set; }

    public int NavigationStyle { get; set; }

    public int RenderingMode { get; set; }

    public double NearLimit { get; set; } = 1.0;

    public double FarLimit { get; set; } = 1000.0;

    public int ClippingMode { get; set; }

    public bool Foggy { get; set; }

    public bool Ground { get; set; }

    private static double[] ToArray(object[] values)
    {
        var result = new double[values.Length];

        for (int index = 0; index < values.Length; index++)
        {
            result[index] = values[index] is double number ? number : 0;
        }

        return result;
    }
}

/// <summary>
/// A managed stand in for a three dimensional viewpoint.
/// </summary>
internal sealed class FakeComViewpoint3D : IComViewpoint3D
{
    public void GetOrigin(ref object[] origin)
    {
        origin[0] = 1.0;
        origin[1] = 2.0;
        origin[2] = 3.0;
    }

    public void PutOrigin(ref object[] origin)
    {
        Origin = ToArray(origin);
    }

    internal double[]? Origin { get; private set; }

    public double FocusDistance { get; set; } = 100.0;

    public void GetSightDirection(ref object[] sight)
    {
        sight[0] = 0.0;
        sight[1] = 0.0;
        sight[2] = -1.0;
    }

    public void PutSightDirection(ref object[] sight)
    {
        Sight = ToArray(sight);
    }

    internal double[]? Sight { get; private set; }

    public void GetUpDirection(ref object[] up)
    {
        up[0] = 0.0;
        up[1] = 1.0;
        up[2] = 0.0;
    }

    public void PutUpDirection(ref object[] up)
    {
        Up = ToArray(up);
    }

    internal double[]? Up { get; private set; }

    public int ProjectionMode { get; set; }

    public double Zoom { get; set; } = 1.0;

    public double FieldOfView { get; set; } = 30.0;

    private static double[] ToArray(object[] values)
    {
        var result = new double[values.Length];

        for (int index = 0; index < values.Length; index++)
        {
            result[index] = values[index] is double number ? number : 0;
        }

        return result;
    }
}

/// <summary>
/// A managed stand in for a light source collection.
/// </summary>
internal sealed class FakeComLightSources : IComLightSources, IComCollection
{
    private readonly List<IComLightSource> _items = new();

    public int Count => _items.Count;

    public string Name => "Light sources";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public IComLightSource Item(int index) => _items[index - 1];

    public IComLightSource Add()
    {
        var light = new FakeComLightSource();

        _items.Add(light);

        return light;
    }

    public void Remove(int index)
    {
        _items.RemoveAt(index - 1);
    }
}

/// <summary>
/// A managed stand in for a light source.
/// </summary>
internal sealed class FakeComLightSource : IComLightSource
{
    public void GetDirection(ref object[] direction)
    {
        direction[0] = 0.5;
        direction[1] = 0.5;
        direction[2] = 0.5;
    }

    public void PutDirection(ref object[] direction)
    {
    }
}

/// <summary>
/// A managed stand in for a CATIA camera.
/// </summary>
internal sealed class FakeComCamera : IComCamera
{
    public int Type => 1;
}
