using System.Runtime.InteropServices;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A COM exception that carries an HRESULT and an inner exception.
/// The framework COMException has no constructor for both, but the
/// HRESULT can be set by a derived type.
/// </summary>
internal sealed class FakeComException : COMException
{
    internal FakeComException(
        string message,
        int hResult,
        Exception? innerException)
        : base(message, innerException)
    {
        HResult = hResult;
    }
}
