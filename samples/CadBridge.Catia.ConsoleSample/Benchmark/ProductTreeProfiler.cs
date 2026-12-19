using CadBridge.Catia.Products;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Walks a product tree through the public API and measures
/// the duration of every COM call separately.
/// The traversal mirrors the SDK extractor call for call
/// so that the profile explains the GetTree duration.
/// </summary>
internal sealed class ProductTreeProfiler
{
    private readonly CallProfiler _profiler;

    private ProductTreeProfiler(CallProfiler profiler)
    {
        _profiler = profiler;
    }

    /// <summary>
    /// Profiles one traversal of the given root product.
    /// </summary>
    internal static ProductTreeProfiler Profile(Product root)
    {
        return Profile(root, new CallProfiler());
    }

    /// <summary>
    /// Profiles one traversal of the given root product and
    /// accumulates the call durations into the given profiler.
    /// </summary>
    internal static ProductTreeProfiler Profile(
        Product root,
        CallProfiler profiler)
    {
        var instance = new ProductTreeProfiler(profiler);

        instance.Execute(root);

        return instance;
    }

    /// <summary>
    /// Gets the number of visited nodes.
    /// </summary>
    internal int NodeCount { get; private set; }

    /// <summary>
    /// Gets the measured wall clock duration of the traversal.
    /// </summary>
    internal double DurationMs { get; private set; }

    /// <summary>
    /// Gets the summary of the traversed tree.
    /// </summary>
    internal ProductTreeSummary Summary { get; private set; } =
        new();

    /// <summary>
    /// Gets the per operation entries.
    /// </summary>
    internal List<ProfileEntry> ToEntries()
    {
        return _profiler.ToEntries();
    }

    /// <summary>
    /// Gets the measured duration of all COM calls.
    /// The profiler can be shared between rounds, so the value
    /// accumulates over every round it recorded.
    /// </summary>
    internal double CallDurationMs => _profiler.TotalDurationMs;

    private void Execute(Product root)
    {
        long start = _profiler.Timestamp;

        var tree = Visit(root, isRoot: true);

        DurationMs = (_profiler.Timestamp - start)
            * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        Summary = ProductTreeSummary.Calculate(tree);
    }

    private ProductTreeNode Visit(Product product, bool isRoot)
    {
        NodeCount++;

        long start = _profiler.Timestamp;

        string name = product.Name;

        _profiler.Record("Name", start);

        string partNumber;
        string revision;

        if (isRoot)
        {
            start = _profiler.Timestamp;

            partNumber = product.PartNumber;

            _profiler.Record("PartNumber", start);

            start = _profiler.Timestamp;

            revision = product.Revision;

            _profiler.Record("Revision", start);
        }
        else
        {
            start = _profiler.Timestamp;

            Product reference = product.ReferenceProduct;

            _profiler.Record("ReferenceProduct", start);

            start = _profiler.Timestamp;

            partNumber = reference.PartNumber;

            _profiler.Record("PartNumber", start);

            start = _profiler.Timestamp;

            revision = reference.Revision;

            _profiler.Record("Revision", start);
        }

        start = _profiler.Timestamp;

        var products = product.Products;

        _profiler.Record("Products", start);

        start = _profiler.Timestamp;

        int count = products.Count;

        _profiler.Record("Count", start);

        var children = new List<ProductTreeNode>(count);

        for (int index = 1; index <= count; index++)
        {
            start = _profiler.Timestamp;

            Product child = products.Item(index);

            _profiler.Record("Item", start);

            children.Add(Visit(child, isRoot: false));
        }

        return new ProductTreeNode(
            name,
            partNumber,
            children.AsReadOnly())
        {
            Revision = revision,
        };
    }
}
