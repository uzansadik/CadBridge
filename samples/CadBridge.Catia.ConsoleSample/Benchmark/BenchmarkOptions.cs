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
    /// Gets the directory the report files are written to.
    /// </summary>
    internal string OutputDirectory { get; init; } = string.Empty;

    /// <summary>
    /// Gets the scenarios to run. Either "a", "b" or "all".
    /// </summary>
    internal string Scenario { get; init; } = "all";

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
