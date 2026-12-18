namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Represents the complete benchmark report.
/// </summary>
internal sealed class BenchmarkReport
{
    /// <summary>
    /// Gets or sets the schema version of the report.
    /// </summary>
    public string SchemaVersion { get; set; } = "1.0";

    /// <summary>
    /// Gets or sets the environment the benchmark ran in.
    /// </summary>
    public BenchmarkEnvironment Environment { get; set; } = new();

    /// <summary>
    /// Gets or sets the settings the benchmark ran with.
    /// </summary>
    public BenchmarkSettings Settings { get; set; } = new();

    /// <summary>
    /// Gets or sets the measured scenarios.
    /// </summary>
    public List<BenchmarkScenarioResult> Scenarios { get; set; } = [];

    /// <summary>
    /// Gets or sets the per COM call profile.
    /// It is null when the profile mode did not run.
    /// </summary>
    public BenchmarkProfile? Profile { get; set; }

    /// <summary>
    /// Gets or sets the consistency verdict of the measured trees.
    /// </summary>
    public BenchmarkConsistency Consistency { get; set; } = new();
}

/// <summary>
/// Represents the environment metadata of a benchmark run.
/// </summary>
internal sealed class BenchmarkEnvironment
{
    /// <summary>
    /// Gets or sets the UTC generation timestamp.
    /// </summary>
    public string GeneratedAtUtc { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the local generation timestamp.
    /// </summary>
    public string GeneratedAtLocal { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source revision the benchmark ran against.
    /// </summary>
    public string Commit { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SDK version used to build the sample.
    /// </summary>
    public string BuildSdkVersion { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the runtime the sample executed on.
    /// </summary>
    public string RuntimeDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the runtime identifier.
    /// </summary>
    public string RuntimeIdentifier { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the process architecture of the sample.
    /// </summary>
    public string ProcessArchitecture { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the operating system architecture.
    /// </summary>
    public string OSArchitecture { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the operating system description.
    /// </summary>
    public string OSDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CATIA application caption.
    /// </summary>
    public string CatiaCaption { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CATIA release token, for example B32.
    /// </summary>
    public string CatiaRelease { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CATIA executable file name.
    /// </summary>
    public string CatiaExecutableName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of the measured active document.
    /// </summary>
    public string ActiveDocumentType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the process the client memory columns belong to.
    /// </summary>
    public string MonitoredProcess { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the observed CATIA process name.
    /// </summary>
    public string CatiaProcessName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether CATIA process memory was measured.
    /// </summary>
    public bool CatiaProcessMemoryMeasured { get; set; }

    /// <summary>
    /// Gets or sets the reason the CATIA process is not observed.
    /// </summary>
    public string CatiaProcessUnavailableReason { get; set; } = string.Empty;
}

/// <summary>
/// Represents the per COM call profile of a product tree traversal.
/// </summary>
internal sealed class BenchmarkProfile
{
    /// <summary>
    /// Gets or sets the number of profiled rounds.
    /// </summary>
    public int Rounds { get; set; }

    /// <summary>
    /// Gets or sets the number of visited nodes in one round.
    /// </summary>
    public int NodeCount { get; set; }

    /// <summary>
    /// Gets or sets the average wall clock duration of one traversal.
    /// </summary>
    public double DurationMs { get; set; }

    /// <summary>
    /// Gets or sets the average duration covered by COM calls.
    /// </summary>
    public double CallDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the average duration that no COM call covers.
    /// It contains the managed tree construction.
    /// </summary>
    public double UnattributedDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the total number of COM calls in one round.
    /// </summary>
    public long CallCount { get; set; }

    /// <summary>
    /// Gets or sets the per operation entries.
    /// </summary>
    public List<ProfileEntry> Entries { get; set; } = [];

    /// <summary>
    /// Gets or sets the tree signature of the profiled traversal.
    /// It must match the signature of the GetTree runs.
    /// </summary>
    public string Signature { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a note about the profile method.
    /// </summary>
    public string Method { get; set; } = string.Empty;
}

/// <summary>
/// Represents the duration of one kind of COM call.
/// </summary>
internal sealed class ProfileEntry
{
    /// <summary>
    /// Gets or sets the operation name.
    /// </summary>
    public string Operation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of calls in one round.
    /// </summary>
    public long CallCount { get; set; }

    /// <summary>
    /// Gets or sets the total duration of the calls in one round.
    /// </summary>
    public double TotalDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the average duration of one call.
    /// </summary>
    public double AverageDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the share of the measured call duration.
    /// </summary>
    public double Percent { get; set; }
}

/// <summary>
/// Represents the settings a benchmark run used.
/// </summary>
internal sealed class BenchmarkSettings
{
    /// <summary>
    /// Gets or sets the number of warm up rounds per scenario.
    /// </summary>
    public int WarmupIterations { get; set; }

    /// <summary>
    /// Gets or sets the number of measured rounds per scenario.
    /// </summary>
    public int Iterations { get; set; }

    /// <summary>
    /// Gets or sets the selected scenarios.
    /// </summary>
    public string Scenario { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the measured region.
    /// </summary>
    public string MeasuredRegion { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the allocation measurement.
    /// </summary>
    public string AllocationRegion { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether forced garbage collection
    /// was performed between rounds.
    /// </summary>
    public bool ForcedGarbageCollection { get; set; }
}

/// <summary>
/// Represents the result of a single benchmark scenario.
/// </summary>
internal sealed class BenchmarkScenarioResult
{
    /// <summary>
    /// Gets or sets the scenario identifier.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the scenario description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the measured rounds.
    /// </summary>
    public List<BenchmarkRound> Rounds { get; set; } = [];

    /// <summary>
    /// Gets or sets the statistics of the GetTree duration.
    /// </summary>
    public BenchmarkStatistics TreeDuration { get; set; } = new();

    /// <summary>
    /// Gets or sets the statistics of the connect duration.
    /// It is only filled for scenario B.
    /// </summary>
    public BenchmarkStatistics ConnectDuration { get; set; } = new();

    /// <summary>
    /// Gets or sets the statistics of the total round duration.
    /// It is only filled for scenario B.
    /// </summary>
    public BenchmarkStatistics TotalDuration { get; set; } = new();

    /// <summary>
    /// Gets or sets the statistics of the allocated bytes per round.
    /// </summary>
    public BenchmarkStatistics AllocatedBytes { get; set; } = new();
}

/// <summary>
/// Represents a single measured round.
/// </summary>
internal sealed class BenchmarkRound
{
    /// <summary>
    /// Gets or sets the one based round number.
    /// </summary>
    public int Iteration { get; set; }

    /// <summary>
    /// Gets or sets the GetTree duration in milliseconds.
    /// </summary>
    public double TreeDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the connect duration in milliseconds.
    /// It is null for scenario A.
    /// </summary>
    public double? ConnectDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the total round duration in milliseconds.
    /// It is null for scenario A.
    /// </summary>
    public double? TotalDurationMs { get; set; }

    /// <summary>
    /// Gets or sets the bytes allocated by the measured thread during GetTree.
    /// </summary>
    public long AllocatedBytes { get; set; }

    /// <summary>
    /// Gets or sets the managed heap size after the round.
    /// </summary>
    public long TotalManagedMemoryBytes { get; set; }

    /// <summary>
    /// Gets or sets the cumulative generation 0 collection count.
    /// </summary>
    public int Gen0Collections { get; set; }

    /// <summary>
    /// Gets or sets the cumulative generation 1 collection count.
    /// </summary>
    public int Gen1Collections { get; set; }

    /// <summary>
    /// Gets or sets the cumulative generation 2 collection count.
    /// </summary>
    public int Gen2Collections { get; set; }

    /// <summary>
    /// Gets or sets the private bytes of the client process after the round.
    /// </summary>
    public long ClientPrivateBytes { get; set; }

    /// <summary>
    /// Gets or sets the private bytes of the CATIA process after the round.
    /// It is zero when the CATIA process is not observed.
    /// </summary>
    public long CatiaPrivateBytes { get; set; }

    /// <summary>
    /// Gets or sets the working set of the CATIA process after the round.
    /// It is zero when the CATIA process is not observed.
    /// </summary>
    public long CatiaWorkingSetBytes { get; set; }

    /// <summary>
    /// Gets or sets the number of COM references the session tracked
    /// during the measured call.
    /// </summary>
    public int TrackedReferencesAdded { get; set; }

    /// <summary>
    /// Gets or sets the number of COM references the session tracks
    /// after the round.
    /// </summary>
    public int TrackedReferenceCount { get; set; }

    /// <summary>
    /// Gets or sets the number of collected references that are still
    /// waiting for the next compaction after the round.
    /// </summary>
    public int DeadReferenceCount { get; set; }

    /// <summary>
    /// Gets or sets the number of compactions the session performed
    /// after the round.
    /// </summary>
    public int CompactionCount { get; set; }

    /// <summary>
    /// Gets or sets the total node count of the produced tree.
    /// </summary>
    public int TotalNodeCount { get; set; }

    /// <summary>
    /// Gets or sets the leaf node count of the produced tree.
    /// </summary>
    public int LeafNodeCount { get; set; }

    /// <summary>
    /// Gets or sets the branch node count of the produced tree.
    /// </summary>
    public int BranchNodeCount { get; set; }

    /// <summary>
    /// Gets or sets the maximum depth of the produced tree.
    /// </summary>
    public int MaxDepth { get; set; }

    /// <summary>
    /// Gets or sets the maximum child count of the produced tree.
    /// </summary>
    public int MaxChildCount { get; set; }

    /// <summary>
    /// Gets or sets the distinct part number count of the produced tree.
    /// </summary>
    public int UniquePartNumberCount { get; set; }

    /// <summary>
    /// Gets or sets the tree signature of the produced tree.
    /// </summary>
    public string Signature { get; set; } = string.Empty;
}

/// <summary>
/// Represents the statistics of a duration series.
/// </summary>
internal sealed class BenchmarkStatistics
{
    /// <summary>
    /// Gets or sets the number of samples.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Gets or sets the minimum value.
    /// </summary>
    public double Min { get; set; }

    /// <summary>
    /// Gets or sets the median value.
    /// </summary>
    public double Median { get; set; }

    /// <summary>
    /// Gets or sets the maximum value.
    /// </summary>
    public double Max { get; set; }

    /// <summary>
    /// Gets or sets the mean value.
    /// </summary>
    public double Mean { get; set; }
}

/// <summary>
/// Represents the consistency verdict across the measured rounds.
/// </summary>
internal sealed class BenchmarkConsistency
{
    /// <summary>
    /// Gets or sets whether every round produced the same tree signature.
    /// </summary>
    public bool SignaturesMatchAcrossRounds { get; set; }

    /// <summary>
    /// Gets or sets whether the scenarios produced the same tree signature.
    /// </summary>
    public bool ScenarioTreesMatch { get; set; }

    /// <summary>
    /// Gets or sets whether the timing comparison is valid.
    /// It is false when the produced trees differ.
    /// </summary>
    public bool ComparisonValid { get; set; }

    /// <summary>
    /// Gets or sets the distinct signature count observed.
    /// </summary>
    public int DistinctSignatureCount { get; set; }

    /// <summary>
    /// Gets or sets the note explaining the verdict.
    /// </summary>
    public string Note { get; set; } = string.Empty;
}
