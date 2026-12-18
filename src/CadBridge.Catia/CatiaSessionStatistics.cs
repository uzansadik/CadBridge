namespace CadBridge.Catia;

/// <summary>
/// Represents diagnostic counters of a CATIA session.
/// </summary>
public sealed record CatiaSessionStatistics
{
    /// <summary>
    /// Gets the number of COM references the session currently tracks.
    /// </summary>
    public int TrackedReferenceCount { get; init; }

    /// <summary>
    /// Gets the total number of COM references tracked during the
    /// lifetime of the session.
    /// </summary>
    public int TotalTrackedCount { get; init; }

    /// <summary>
    /// Gets the number of tracked references whose owner is still alive.
    /// </summary>
    public int LiveReferenceCount { get; init; }

    /// <summary>
    /// Gets the number of tracked references whose owner was collected
    /// but that are still waiting for the next compaction.
    /// </summary>
    public int DeadReferenceCount { get; init; }

    /// <summary>
    /// Gets the number of times the session compacted its reference list.
    /// </summary>
    public int CompactionCount { get; init; }

    /// <summary>
    /// Gets the total number of collected references removed by compaction.
    /// </summary>
    public int RemovedReferenceCount { get; init; }

    /// <summary>
    /// Gets whether the session was disposed.
    /// </summary>
    public bool IsDisposed { get; init; }
}
