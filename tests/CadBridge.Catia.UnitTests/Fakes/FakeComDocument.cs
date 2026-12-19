using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for a CATIA document.
/// It can be switched into a failed state to simulate a closed
/// document or a lost connection.
/// </summary>
internal sealed class FakeComDocument : IComDocument, IComAnyObject
{
    private Exception? _failure;

    internal FakeComDocument(string name = "FakeDocument")
    {
        _name = name;
    }

    public string Name
    {
        get
        {
            Guard();

            return _name;
        }

        set
        {
            Guard();

            _name = value;
        }
    }

    private string _name;

    /// <summary>
    /// Makes every further call fail with the given exception.
    /// </summary>
    internal void Fail(Exception failure)
    {
        _failure = failure;
    }

    /// <summary>
    /// Simulates a document that was closed in CATIA.
    /// </summary>
    internal void SimulateClosed()
    {
        Fail(new FakeComException(
            "The object has been disconnected from its server.",
            unchecked((int)0x80010108),
            null));
    }

    private void Guard()
    {
        if (_failure is not null)
        {
            throw _failure;
        }
    }

    public IComApplication Application => new FakeComApplication(this);

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    public string FullName
    {
        get
        {
            Guard();

            return $@"C:\Fake\{Name}.CATProduct";
        }
    }

    public string Path
    {
        get
        {
            Guard();

            return @"C:\Fake";
        }
    }

    public bool ReadOnly
    {
        get
        {
            Guard();

            return false;
        }
    }

    public bool Saved
    {
        get
        {
            Guard();

            return true;
        }
    }

    public bool SeeHiddenElements { get; set; }

    public IComCameras Cameras => throw new NotSupportedException();

    public object Selection => throw new NotSupportedException();

    public string CurrentLayer
    {
        get
        {
            Guard();

            return "Main";
        }
    }

    public string CurrentFilter
    {
        get
        {
            Guard();

            return string.Empty;
        }
    }

    public object NewWindow() => throw new NotSupportedException();

    public void Activate()
    {
        Guard();
    }

    public void Save()
    {
        Guard();
    }

    public void SaveAs(ref string fileName)
    {
        Guard();
    }

    public void ExportData(ref string fileName, ref string format)
    {
        Guard();
    }

    public void Close()
    {
        Guard();

        Fail(new FakeComException(
            "The object has been disconnected from its server.",
            unchecked((int)0x80010108),
            null));
    }

    public object GetWorkbench(ref string workbenchName) =>
        throw new NotSupportedException();
}
