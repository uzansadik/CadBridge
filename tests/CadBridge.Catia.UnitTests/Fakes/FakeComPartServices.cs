using CadBridge.Catia.Interop.Interfaces;

namespace CadBridge.Catia.UnitTests.Fakes;

/// <summary>
/// A managed stand in for the part services of a part.
/// It hands out a collection of references the way CATIA does, with
/// the collection reachable through the collection interface only.
/// </summary>
internal sealed class FakeComPartServices : IComPartServices
{
    internal FakeComPartServices(
        FakeComReferenceCollection collection)
    {
        Collection = collection;
    }

    internal FakeComReferenceCollection Collection { get; }

    public string Name { get; set; } = "CATPartServices";

    public object GetSubElements(
        object element,
        int dimension,
        bool duplicates)
    {
        LastElement = element;

        LastDimension = dimension;

        LastDuplicates = duplicates;

        return Collection;
    }

    public object GetNearSubElements(
        object element,
        int dimension,
        object nearElement,
        bool duplicates)
    {
        LastElement = element;

        LastDimension = dimension;

        LastNearElement = nearElement;

        LastDuplicates = duplicates;

        return Collection;
    }

    internal object? LastElement { get; private set; }

    internal int LastDimension { get; private set; }

    internal bool LastDuplicates { get; private set; }

    internal object? LastNearElement { get; private set; }
}

/// <summary>
/// A managed stand in for the collection of references that the part
/// services return.
/// </summary>
internal sealed class FakeComReferenceCollection : IComCollection
{
    private readonly List<IComReference> _items = new();

    internal FakeComReferenceCollection(int count)
    {
        for (int index = 1; index <= count; index++)
        {
            _items.Add(new FakeComReference($"Face of Pad.{index}"));
        }
    }

    public int Count => _items.Count;

    public string Name => "References";

    public IComApplication Application => throw new NotSupportedException();

    public object Parent => throw new NotSupportedException();

    public object GetItem(ref string idName) =>
        throw new NotSupportedException();

    internal IComReference ItemAt(int index) => _items[index - 1];
}

/// <summary>
/// A managed stand in for a reference to a geometric element.
/// </summary>
internal sealed class FakeComReference : IComReference
{
    internal FakeComReference(string displayName)
    {
        DisplayName = displayName;
    }

    public string DisplayName { get; }

    public IComReference ComposeWith(IComReference reference) => this;
}
