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
    private readonly ComReference<IComCollection> _reference;

    private IComCollection Com => _reference.Value;

    internal ComSession Session { get; }

    internal CatiaCollection(
        ComSession session,
        IComCollection com)
    {
        Session = session;
        _reference = session.Track(com);
    }

    /// <summary>
    /// Gets the collection name.
    /// </summary>
    public string Name => Com.Name;

    /// <summary>
    /// Gets the number of items in the collection.
    /// </summary>
    public int Count => Com.Count;

    /// <summary>
    /// Gets an item using its one-based CATIA index.
    /// </summary>
    /// <param name="index">The one-based index.</param>
    public abstract T Item(int index);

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