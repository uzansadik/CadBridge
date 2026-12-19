using System.Runtime.CompilerServices;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia;

/// <summary>
/// Represents the selection of a document.
/// </summary>
public sealed class Selection : CatiaObject
{
    internal Selection(
        ComSession session,
        IComSelection com)
        : base(session, com, nameof(IComSelection))
    {
    }

    private IComSelection Com => View<IComSelection>();

    /// <summary>
    /// Gets the number of selected elements.
    /// </summary>
    public int Count => Com.Count;

    /// <summary>
    /// Removes every selected element.
    /// </summary>
    public void Clear()
    {
        Com.Clear();
    }

    /// <summary>
    /// Gets a selected element by its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public SelectedElement Item(int index)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 1);

        object value = index;

        return new SelectedElement(Session, Com.Item(ref value));
    }

    /// <summary>
    /// Gets a selected element by its one-based CATIA index.
    /// </summary>
    [IndexerName("SelectedElementAt")]
    public SelectedElement this[int index] => Item(index);
}
