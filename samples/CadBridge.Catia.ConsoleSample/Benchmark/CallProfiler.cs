using System.Diagnostics;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Accumulates the duration of individual COM calls by operation name.
/// </summary>
internal sealed class CallProfiler
{
    private readonly Dictionary<string, CallCounter> _counters =
        new(StringComparer.Ordinal);

    /// <summary>
    /// Gets the current high resolution timestamp.
    /// </summary>
    internal long Timestamp => Stopwatch.GetTimestamp();

    /// <summary>
    /// Gets the number of recorded operations.
    /// </summary>
    internal int OperationCount => _counters.Count;

    /// <summary>
    /// Gets the total number of recorded calls.
    /// </summary>
    internal long CallCount
    {
        get
        {
            long total = 0;

            foreach (var counter in _counters.Values)
            {
                total += counter.Count;
            }

            return total;
        }
    }

    /// <summary>
    /// Gets the total measured duration of all calls.
    /// </summary>
    internal double TotalDurationMs
    {
        get
        {
            long ticks = 0;

            foreach (var counter in _counters.Values)
            {
                ticks += counter.Ticks;
            }

            return ToMilliseconds(ticks);
        }
    }

    /// <summary>
    /// Records the duration of one call.
    /// </summary>
    internal void Record(string operation, long startTimestamp)
    {
        long elapsed = Stopwatch.GetTimestamp() - startTimestamp;

        if (!_counters.TryGetValue(
            operation,
            out CallCounter? counter))
        {
            counter = new CallCounter();

            _counters[operation] = counter;
        }

        counter.Count++;

        counter.Ticks += elapsed;
    }

    /// <summary>
    /// Converts the accumulated counters into report entries
    /// ordered by duration.
    /// </summary>
    internal List<ProfileEntry> ToEntries()
    {
        double total = TotalDurationMs;

        var entries = new List<ProfileEntry>(_counters.Count);

        foreach (var pair in _counters)
        {
            var counter = pair.Value;

            double duration = ToMilliseconds(counter.Ticks);

            entries.Add(new ProfileEntry
            {
                Operation = pair.Key,
                CallCount = counter.Count,
                TotalDurationMs = duration,
                AverageDurationMs = counter.Count == 0
                    ? 0
                    : duration / counter.Count,
                Percent = total <= 0
                    ? 0
                    : duration / total * 100.0,
            });
        }

        entries.Sort((left, right) =>
            right.TotalDurationMs.CompareTo(left.TotalDurationMs));

        return entries;
    }

    private static double ToMilliseconds(long ticks)
    {
        return ticks * 1000.0 / Stopwatch.Frequency;
    }

    private sealed class CallCounter
    {
        internal long Count { get; set; }

        internal long Ticks { get; set; }
    }
}
