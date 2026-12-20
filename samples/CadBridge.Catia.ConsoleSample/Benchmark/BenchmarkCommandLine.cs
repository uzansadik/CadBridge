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
        "Modes:\n" +
        "  -b, --benchmark        Runs the timing and memory benchmark.\n" +
        "      --profile          Profiles the duration of every COM call.\n" +
        "      --probe-documents  Probes the active document guard paths.\n" +
        "      --activate         Lets the probe activate a non product\n" +
        "                         document. It changes the active document\n" +
        "                         of CATIA briefly and restores it.\n" +
        "      --demo-viewing     Runs the read only viewing demo.\n" +
        "      --demo-topology    Runs the read only topology demo.\n" +
        "      --probe-services   Probes the calling conventions of the\n" +
        "                         part services.\n" +
        "      --demo-write       Creates a feature in a temporary copy\n" +
        "                         of a test part.\n" +
        "\n" +
        "Options:\n" +
        "  -i, --iterations <n>        Measured rounds per scenario (default: 10).\n" +
        "  -w, --warmup <n>            Warm up rounds per scenario (default: 1).\n" +
        "      --profile-iterations <n> Profiled rounds (default: 3).\n" +
        "  -o, --output <dir>          Report directory (default: <repo>/artifacts/benchmarks).\n" +
        "  -s, --scenario <id>         Scenario to run: a, b or all (default: all).\n" +
        "  -h, --help                  Shows this help text.\n" +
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
    /// Determines whether any measurement mode was requested.
    /// </summary>
    internal static bool IsMeasurementRequested(string[] args)
    {
        return args.Any(argument =>
            argument is "--benchmark" or "-b" or "--profile"
                or "--probe-documents" or "--type-lib" or "--demo"
                or "--demo-viewing" or "--demo-topology"
                or "--probe-services" or "--demo-write"
                or "--probe-member");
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
        int profileIterations = 3;
        string? output = null;
        string scenario = "all";

        bool runsBenchmark = false;
        bool runsProfile = false;
        bool runsDocumentProbe = false;
        bool runsDemo = false;
        bool runsViewingDemo = false;
        bool runsTopologyDemo = false;
        bool probesServices = false;
        bool runsWriteDemo = false;
        bool activatesNonProductDocument = false;
        string? typeLibraryPath = null;
        string? interfaceName = null;
        string? probeMember = null;

        for (int index = 0; index < args.Length; index++)
        {
            string argument = args[index];

            (string name, string? inlineValue) = Split(argument);

            switch (name)
            {
                case "--benchmark":
                case "-b":
                    runsBenchmark = true;
                    break;

                case "--profile":
                    runsProfile = true;
                    break;

                case "--probe-documents":
                    runsDocumentProbe = true;
                    break;

                case "--demo":
                    runsDemo = true;
                    break;

                case "--demo-viewing":
                    runsViewingDemo = true;
                    break;

                case "--demo-topology":
                    runsTopologyDemo = true;
                    break;

                case "--probe-services":
                    probesServices = true;
                    break;

                case "--demo-write":
                    runsWriteDemo = true;
                    break;

                case "--activate":
                    activatesNonProductDocument = true;
                    break;

                case "--type-lib":
                    if (!TryReadValue(
                        args,
                        ref index,
                        inlineValue,
                        out output))
                    {
                        error = "Invalid value for --type-lib.";
                        return false;
                    }

                    typeLibraryPath = output;

                    break;

                case "--interface":
                    if (!TryReadValue(
                        args,
                        ref index,
                        inlineValue,
                        out output))
                    {
                        error = "Invalid value for --interface.";
                        return false;
                    }

                    interfaceName = output;

                    break;

                case "--probe-member":
                    if (!TryReadValue(
                        args,
                        ref index,
                        inlineValue,
                        out output))
                    {
                        error = "Invalid value for --probe-member.";
                        return false;
                    }

                    probeMember = output;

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

                case "--profile-iterations":
                    if (!TryReadInt(
                        args,
                        ref index,
                        inlineValue,
                        out profileIterations))
                    {
                        error = "Invalid value for --profile-iterations.";
                        return false;
                    }

                    if (profileIterations < 1)
                    {
                        error = "--profile-iterations must be at least 1.";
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
            ProfileIterations = profileIterations,
            OutputDirectory = output is null
                ? DefaultOutputDirectory()
                : Path.GetFullPath(output),
            Scenario = scenario,
            RunsBenchmark = runsBenchmark,
            RunsProfile = runsProfile,
            RunsDocumentProbe = runsDocumentProbe,
            RunsDemo = runsDemo,
            RunsViewingDemo = runsViewingDemo,
            RunsTopologyDemo = runsTopologyDemo,
            ProbesServices = probesServices,
            RunsWriteDemo = runsWriteDemo,
            ActivatesNonProductDocument = activatesNonProductDocument,
            TypeLibraryPath = typeLibraryPath,
            InterfaceName = interfaceName,
            ProbeMember = probeMember,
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
