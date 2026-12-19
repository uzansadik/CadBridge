namespace CadBridge.Catia.Viewing;

/// <summary>
/// The type of a CATIA camera.
/// </summary>
public enum CameraType
{
    /// <summary>A two dimensional camera.</summary>
    TwoDimensional = 0,

    /// <summary>A three dimensional camera.</summary>
    ThreeDimensional = 1,
}

/// <summary>
/// The projection of a three dimensional viewpoint.
/// </summary>
public enum ProjectionMode
{
    /// <summary>Conic projection.</summary>
    Conic = 0,

    /// <summary>Cylindrical projection.</summary>
    Cylindrical = 1,

    /// <summary>Undefined projection.</summary>
    Undefined = 2,
}

/// <summary>
/// The lighting mode of a three dimensional viewer.
/// </summary>
public enum LightingMode
{
    /// <summary>Infinite light source.</summary>
    InfiniteLightSource = 0,

    /// <summary>Neon light source.</summary>
    NeonLightSource = 1,
}

/// <summary>
/// The navigation style of a three dimensional viewer.
/// </summary>
public enum NavigationStyle
{
    /// <summary>Examine navigation.</summary>
    Examine = 0,

    /// <summary>Walk navigation.</summary>
    Walk = 1,

    /// <summary>Fly navigation.</summary>
    Fly = 2,
}

/// <summary>
/// The rendering mode of a three dimensional viewer.
/// </summary>
public enum RenderingMode
{
    /// <summary>Shading.</summary>
    Shading = 0,

    /// <summary>Shading with edges.</summary>
    ShadingWithEdges = 1,

    /// <summary>Wire frame.</summary>
    WireFrame = 2,

    /// <summary>Hidden lines removal.</summary>
    HiddenLinesRemoval = 3,

    /// <summary>Quick hidden lines removal.</summary>
    QuickHiddenLinesRemoval = 4,

    /// <summary>Material.</summary>
    Material = 5,

    /// <summary>Material with edges.</summary>
    MaterialWithEdges = 6,

    /// <summary>Shading with edges and hidden edges.</summary>
    ShadingWithEdgesAndHiddenEdges = 7,

    /// <summary>Shading with edges without smooth edges.</summary>
    ShadingWithEdgesWithoutSmoothEdges = 8,

    /// <summary>Wire frame without smooth edges and vertices.</summary>
    WireFrameWithoutSmoothEdgesWithoutVertices = 9,

    /// <summary>Wire frame with half smooth edges and without vertices.</summary>
    WireFrameWithHalfSmoothEdgesWithoutVertices = 10,

    /// <summary>Shading with edges and outlines.</summary>
    ShadingWithEdgesWithOutlines = 11,

    /// <summary>Quick hidden lines removal without vertices.</summary>
    QuickHiddenLinesRemovalWithoutVertices = 12,

    /// <summary>Quick hidden lines removal with hidden edges and outlines.</summary>
    QuickHiddenLinesRemovalWithHiddenEdgesWithOutlines = 13,

    /// <summary>Quick hidden lines removal with hidden edges, outlines and without vertices.</summary>
    QuickHiddenLinesRemovalWithHiddenEdgesWithOutlinesWithoutVertices = 14,

    /// <summary>Wire frame with half smooth edge and outlines, without vertices.</summary>
    WireFrameWithHalfSmoothEdgeWithOutlinesWithoutSmoothEdgesWithoutVertices = 15,

    /// <summary>Wire frame with outlines without smooth edges and without vertices.</summary>
    WireFrameWithOutlinesWithoutSmoothEdgesWithoutVertices = 16,

    /// <summary>Quick hidden lines removal with hidden edges, outlines, without smooth edges and without vertices.</summary>
    QuickHiddenLinesRemovalWithHiddenEdgesWithOutlinesWithoutSmoothEdgesWithoutVertices = 17,

    /// <summary>Quick hidden lines removal with hidden edges, half smooth edge, without vertices.</summary>
    QuickHiddenLinesRemovalWithHiddenEdgesWithHalfSmoothEdgeWithoutVertices = 18,

    /// <summary>Quick hidden lines removal without smooth edges and without vertices.</summary>
    QuickHiddenLinesRemovalWithoutSmoothEdgesWithoutVertices = 19,

    /// <summary>Quick hidden lines removal with half smooth edge and without vertices.</summary>
    QuickHiddenLinesRemovalWithHalfSmoothEdgeWithoutVertices = 20,

    /// <summary>Shading with edges, half smooth edge, without vertices.</summary>
    ShadingWithEdgesWithHalfSmoothEdgeWithoutVertices = 21,

    /// <summary>Shading with edges and half smooth edge.</summary>
    ShadingWithEdgesWithHalfSmoothEdge = 22,
}

/// <summary>
/// The clipping mode of a three dimensional viewer.
/// </summary>
public enum ClippingMode
{
    /// <summary>No clipping.</summary>
    Clear = 0,

    /// <summary>Clip the near plane.</summary>
    Near = 1,

    /// <summary>Clip the far plane.</summary>
    Far = 2,

    /// <summary>Clip the near and the far plane.</summary>
    NearAndFar = 3,
}
