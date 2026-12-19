using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Parameters;

/// <summary>
/// Represents a parameter of a part.
/// </summary>
public sealed class Parameter : CatiaObject
{
    internal Parameter(
        ComSession session,
        IComParameter com)
        : base(session, com, nameof(IComParameter))
    {
    }

    private IComParameter Com => View<IComParameter>();

    /// <summary>
    /// Gets the value of the parameter as text.
    /// The text follows the unit of the parameter.
    /// </summary>
    public string ValueAsString => Com.ValueAsString();

    /// <summary>
    /// Gets whether the parameter is read only.
    /// </summary>
    public bool IsReadOnly => Com.ReadOnly;
}
