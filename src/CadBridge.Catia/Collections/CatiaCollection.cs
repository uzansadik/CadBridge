using System.Collections;
using CadBridge.Catia.Interop;
using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.Collections;

/// <summary>
/// Represents a generic collection of CATIA automation objects.
/// </summary>
/// <typeparam name="T">The collection item type.</typeparam>
public abstract class CatiaCollection<T> : IEnumerable<T>
    where T : class
{
    private readonly ComReference _reference;

    internal ComSession Session { get; }

    internal CatiaCollection(
        ComSession session,
        object com,
        string name)
    {
        Session = session;

        _reference = session.Track(com, name);
    }

    /// <summary>
    /// Gets the collection name.
    /// </summary>
    public string Name =>
        ((IComCollection)_reference.Value).Name;

    /// <summary>
    /// Gets the number of items in the collection.
    /// </summary>
    public int Count =>
        ((IComCollection)_reference.Value).Count;

    /// <summary>
    /// Gets an item using its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public abstract T Item(int index);

    /// <summary>
    /// Returns the tracked COM object through another interface view.
    /// The cast resolves through the runtime interface cache,
    /// so no extra tracked reference is needed.
    /// </summary>
    /// <typeparam name="TView">The COM interface to use.</typeparam>
    protected TView View<TView>()
        where TView : class
    {
        return (TView)_reference.Value;
    }

    /// <summary>
    /// Gets the underlying COM object of the collection.
    /// </summary>
    internal object RawCom => _reference.Value;

    /// <summary>
    /// Returns an enumerator for the collection.
    /// </summary>
    public IEnumerator<T> GetEnumerator()
    {
        int count = Count;

        for (int i = 1; i <= count; i++)
        {
            yield return Item(i);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
