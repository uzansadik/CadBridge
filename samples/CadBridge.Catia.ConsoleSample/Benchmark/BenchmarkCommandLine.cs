using System.Globalization;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Parses the benchmark command line arguments.
/// </summary>
internal static class BenchmarkCommandLine
{
    internal const string Usage =
        "Usage: CadBridge.ConsoleSample --benchmark [options]\n" +
        "\n" +
        "Options:\n" +
        "  -i, --iterations <n>  Measured rounds per scenario (default: 10).\n" +
        "  -w, --warmup <n>      Warm up rounds per scenario (default: 1).\n" +
        "  -o, --output <dir>    Report directory (default: <repo>/artifacts/benchmarks).\n" +
        "  -s, --scenario <id>   Scenario to run: a, b or all (default: all).\n" +
        "  -h, --help            Shows this help text.\n" +
        "\n" +
        "The benchmark only reads the active CATIA document.\n" +
        "It never writes documents and never closes CATIA.";

    /// <summary>
    /// Determines whether the help text was requested.
    /// </summary>
    internal static bool IsHelpRequested(string[] args)
    {
        return args.Any(argument =>
            argument is "--help" or "-h" or "/?");
    }

    /// <summary>
    /// Determines whether the benchmark mode was requested.
    /// </summary>
    internal static bool IsBenchmarkRequested(string[] args)
    {
        return args.Any(argument =>
            argument is "--benchmark" or "-b");
    }

    /// <summary>
    /// Parses the benchmark arguments.
    /// </summary>
    internal static bool TryParse(
        string[] args,
        out BenchmarkOptions options,
        out string error)
    {
        options = new BenchmarkOptions();
        error = string.Empty;

        int iterations = 10;
        int warmup = 1;
        string? output = null;
        string scenario = "all";

        for (int index = 0; index < args.Length; index++)
        {
            string argument = args[index];

            (string name, string? inlineValue) = Split(argument);

            switch (name)
            {
                case "--benchmark":
                case "-b":
                    break;

                case "--iterations":
                case "-i":
                    if (!TryReadInt(
                        args,
                        ref index,
                        inlineValue,
                        out iterations))
                    {
                        error = "Invalid value for --iterations.";
                        return false;
                    }

                    if (iterations < 1)
                    {
                        error = "--iterations must be at least 1.";
                        return false;
                    }

                    break;

                case "--warmup":
                case "-w":
                    if (!TryReadInt(
                        args,
                        ref index,
                        inlineValue,
                        out warmup))
                    {
                        error = "Invalid value for --warmup.";
                        return false;
                    }

                    if (warmup < 0)
                    {
                        error = "--warmup cannot be negative.";
                        return false;
                    }

                    break;

                case "--output":
                case "-o":
                    if (!TryReadValue(
                        args,
                        ref index,
                        inlineValue,
                        out output))
                    {
                        error = "Invalid value for --output.";
                        return false;
                    }

                    break;

                case "--scenario":
                case "-s":
                    if (!TryReadValue(
                        args,
                        ref index,
                        inlineValue,
                        out output))
                    {
                        error = "Invalid value for --scenario.";
                        return false;
                    }

                    scenario = output!.Trim().ToLowerInvariant();

                    if (scenario is not ("a" or "b" or "all"))
                    {
                        error = "--scenario must be a, b or all.";
                        return false;
                    }

                    break;

                default:
                    error = $"Unknown argument '{argument}'.";
                    return false;
            }
        }

        options = new BenchmarkOptions
        {
            Iterations = iterations,
            WarmupIterations = warmup,
            OutputDirectory = output is null
                ? DefaultOutputDirectory()
                : Path.GetFullPath(output),
            Scenario = scenario,
        };

        return true;
    }

    private static string DefaultOutputDirectory()
    {
        return Path.Combine(
            RepositoryLocator.FindRoot(),
            "artifacts",
            "benchmarks");
    }

    private static (string Name, string? Value) Split(string argument)
    {
        int separator = argument.IndexOf('=');

        return separator < 0
            ? (argument, null)
            : (argument[..separator], argument[(separator + 1)..]);
    }

    private static bool TryReadValue(
        string[] args,
        ref int index,
        string? inlineValue,
        out string value)
    {
        if (inlineValue is not null)
        {
            value = inlineValue;

            return value.Length > 0;
        }

        if (index + 1 < args.Length)
        {
            index++;

            value = args[index];

            return value.Length > 0;
        }

        value = string.Empty;

        return false;
    }

    private static bool TryReadInt(
        string[] args,
        ref int index,
        string? inlineValue,
        out int value)
    {
        if (!TryReadValue(
            args,
            ref index,
            inlineValue,
            out string text))
        {
            value = 0;

            return false;
        }

        return int.TryParse(
            text,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value);
    }
}
