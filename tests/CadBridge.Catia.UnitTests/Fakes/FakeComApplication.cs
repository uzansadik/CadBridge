using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for the CATIA application object.
/// It lets the failure scenarios run without a CATIA session.
/// </summary>
internal sealed class FakeComApplication : IComApplication
{
    private readonly IComDocument? _activeDocument;

    internal FakeComApplication(IComDocument? activeDocument = null)
    {
        _activeDocument = activeDocument;
    }

    public IComDocuments Documents => null!;

    public IComDocument ActiveDocument => _activeDocument!;

    public IComWindows Windows => null!;

    public IComWindow ActiveWindow => null!;

    public string FullName => @"C:\Fake\CNEXT.exe";

    public string Path => @"C:\Fake";

    public int CacheSize { get; set; }

    public bool Visible { get; set; } = true;

    public bool Interactive { get; set; }

    public bool DisplayFileAlerts { get; set; }

    public string Caption => "CATIA V5 (fake)";

    public float Width { get; set; }

    public float Height { get; set; }

    public float Left { get; set; }

    public float Top { get; set; }

    public string GetWorkbenchId() => "Fake";

    public bool RefreshDisplay { get; set; }

    public void Quit()
    {
    }
}
