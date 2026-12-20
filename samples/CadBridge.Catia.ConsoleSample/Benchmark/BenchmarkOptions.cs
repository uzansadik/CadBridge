namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Holds the resolved options of a benchmark run.
/// </summary>
internal sealed class BenchmarkOptions
{
    /// <summary>
    /// Gets the number of warm up rounds executed before the measured rounds.
    /// </summary>
    internal int WarmupIterations { get; init; } = 1;

    /// <summary>
    /// Gets the number of measured rounds per scenario.
    /// </summary>
    internal int Iterations { get; init; } = 10;

    /// <summary>
    /// Gets the number of profiled rounds.
    /// </summary>
    internal int ProfileIterations { get; init; } = 3;

    /// <summary>
    /// Gets the directory the report files are written to.
    /// </summary>
    internal string OutputDirectory { get; init; } = string.Empty;

    /// <summary>
    /// Gets the scenarios to run. Either "a", "b" or "all".
    /// </summary>
    internal string Scenario { get; init; } = "all";

    /// <summary>
    /// Gets whether the timing benchmark runs.
    /// </summary>
    internal bool RunsBenchmark { get; init; }

    /// <summary>
    /// Gets whether the per COM call profile runs.
    /// </summary>
    internal bool RunsProfile { get; init; }

    /// <summary>
    /// Gets whether the document guard probe runs.
    /// </summary>
    internal bool RunsDocumentProbe { get; init; }

    /// <summary>
    /// Gets whether the read only demo runs.
    /// </summary>
    internal bool RunsDemo { get; init; }

    /// <summary>
    /// Gets whether the read only viewing demo runs.
    /// </summary>
    internal bool RunsViewingDemo { get; init; }

    /// <summary>
    /// Gets whether the read only topology demo runs.
    /// </summary>
    internal bool RunsTopologyDemo { get; init; }

    /// <summary>
    /// Gets whether the part services probe runs.
    /// </summary>
    internal bool ProbesServices { get; init; }

    /// <summary>
    /// Gets whether the write demo runs.
    /// </summary>
    internal bool RunsWriteDemo { get; init; }

    /// <summary>
    /// Gets the path of the type library to inspect.
    /// It is null when the type library mode does not run.
    /// </summary>
    internal string? TypeLibraryPath { get; init; }

    /// <summary>
    /// Gets the name of the interface to print.
    /// It is null when every interface is printed.
    /// </summary>
    internal string? InterfaceName { get; init; }

    /// <summary>
    /// Gets the member name to search for. It is null when every
    /// interface is printed.
    /// </summary>
    internal string? MemberName { get; init; }

    /// <summary>
    /// Gets the member name to probe with late binding.
    /// </summary>
    internal string? ProbeMember { get; init; }

    /// <summary>
    /// Gets whether the probe activates a non product document.
    /// It changes the active document of the CATIA session for a
    /// moment and restores it afterwards.
    /// </summary>
    internal bool ActivatesNonProductDocument { get; init; }

    /// <summary>
    /// Gets whether the single connection scenario runs.
    /// </summary>
    internal bool RunsScenarioA =>
        Scenario is "a" or "all";

    /// <summary>
    /// Gets whether the connect per round scenario runs.
    /// </summary>
    internal bool RunsScenarioB =>
        Scenario is "b" or "all";
}
