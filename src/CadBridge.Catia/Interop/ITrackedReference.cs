namespace CadBridge.Catia.Interop;

/// <summary>
/// The marker of a COM reference that the session tracks.
/// </summary>
internal interface ITrackedReference
{
    /// <summary>
    /// Releases the COM object the reference holds.
    /// </summary>
    void Clear();
}
