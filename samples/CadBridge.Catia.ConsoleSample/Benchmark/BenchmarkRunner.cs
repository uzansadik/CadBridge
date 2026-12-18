using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CadBridge.Catia.Documents;
using CadBridge.Catia.Exceptions;
using CadBridge.Catia.Products;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Runs the product tree benchmark against the active CATIA document.
/// </summary>
internal static class BenchmarkRunner
{
    private const string ClientProcessName =
        "client (CadBridge.ConsoleSample)";

    /// <summary>
    /// Runs the benchmark and returns the process exit code.
    /// </summary>
    internal static int Run(BenchmarkOptions options)
    {
        Console.WriteLine(
            "CadBridge.Catia product tree benchmark");

        Console.WriteLine(
            $"  Warm up rounds   : {options.WarmupIterations}");

        Console.WriteLine(
            $"  Measured rounds  : {options.Iterations}");

        Console.WriteLine(
            $"  Scenario         : {options.Scenario}");

        CatiaApplication application;

        try
        {
            application = CatiaApplication.Connect();
        }
        catch (CatiaConnectionException ex)
        {
            Console.Error.WriteLine(
                "Could not connect to a running CATIA session.");

            Console.Error.WriteLine(Describe(ex));

            return 4;
        }

        using (application)
        {
            Document document;

            try
            {
                document = application.ActiveDocument;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(
                    "Could not read the active document.");

                Console.Error.WriteLine(Describe(ex));

                return 3;
            }

            if (!document.IsProductDocument())
            {
                Console.Error.WriteLine(
                    "The active document is not a CATProduct. " +
                    "Open the assembly to measure and run again.");

                return 3;
            }

            var productDocument = document.AsProductDocument();

            bool failed = false;

            var report = new BenchmarkReport
            {
                Environment = BuildEnvironment(application),
                Settings = new BenchmarkSettings
                {
                    WarmupIterations = options.WarmupIterations,
                    Iterations = options.Iterations,
                    Scenario = options.Scenario,
                    MeasuredRegion =
                        "ProductDocument.GetTree() only. " +
                        "Summary calculation, console and file " +
                        "input or output are outside the region.",
                    AllocationRegion =
                        "GC.GetAllocatedBytesForCurrentThread() " +
                        "difference around the same GetTree call.",
                    ForcedGarbageCollection = false,
                },
            };

            if (options.RunsScenarioA)
            {
                failed = !TryRunScenario(
                    () => RunScenarioA(productDocument, options),
                    report,
                    "A");
            }

            if (options.RunsScenarioB)
            {
                failed |= !TryRunScenario(
                    () => RunScenarioB(options),
                    report,
                    "B");
            }

            report.Consistency = BuildConsistency(report);

            var paths = BenchmarkReportWriter.Write(
                report,
                options.OutputDirectory);

            WriteSummary(report, paths);

            if (failed)
            {
                return 6;
            }

            return report.Consistency.ComparisonValid ? 0 : 5;
        }
    }

    private static bool TryRunScenario(
        Func<BenchmarkScenarioResult> action,
        BenchmarkReport report,
        string name)
    {
        try
        {
            report.Scenarios.Add(action());

            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(
                $"Scenario {name} failed. The collected rounds are kept.");

            Console.Error.WriteLine(Describe(ex));

            return false;
        }
    }

    private static BenchmarkScenarioResult RunScenarioA(
        ProductDocument document,
        BenchmarkOptions options)
    {
        var result = new BenchmarkScenarioResult
        {
            Name = "A",
            Description =
                "One connection, consecutive GetTree calls.",
        };

        for (int i = 0; i < options.WarmupIterations; i++)
        {
            var warmupTree = document.GetTree();

            ProductTreeSummary.Calculate(warmupTree);

            warmupTree = null;
        }

        var stopwatch = new Stopwatch();

        for (int iteration = 1;
            iteration <= options.Iterations;
            iteration++)
        {
            var round = MeasureRound(
                document,
                iteration,
                stopwatch);

            result.Rounds.Add(round);

            WriteRound(result, round);
        }

        FillStatistics(result);

        return result;
    }

    private static BenchmarkScenarioResult RunScenarioB(
        BenchmarkOptions options)
    {
        var result = new BenchmarkScenarioResult
        {
            Name = "B",
            Description =
                "Connect, GetTree and dispose in every round.",
        };

        for (int i = 0; i < options.WarmupIterations; i++)
        {
            using (var warmupApplication =
                CatiaApplication.Connect())
            {
                var warmupDocument =
                    warmupApplication.ActiveDocument
                        .AsProductDocument();

                var warmupTree = warmupDocument.GetTree();

                ProductTreeSummary.Calculate(warmupTree);

                warmupTree = null;
            }
        }

        var stopwatch = new Stopwatch();
        var connectStopwatch = new Stopwatch();

        for (int iteration = 1;
            iteration <= options.Iterations;
            iteration++)
        {
            var totalStopwatch = new Stopwatch();

            totalStopwatch.Restart();
            connectStopwatch.Restart();

            BenchmarkRound round;

            using (var application = CatiaApplication.Connect())
            {
                connectStopwatch.Stop();

                var document = application.ActiveDocument
                    .AsProductDocument();

                round = MeasureRound(document, iteration, stopwatch);

                round.ConnectDurationMs =
                    connectStopwatch.Elapsed.TotalMilliseconds;
            }

            totalStopwatch.Stop();

            round.TotalDurationMs =
                totalStopwatch.Elapsed.TotalMilliseconds;

            result.Rounds.Add(round);

            WriteRound(result, round);
        }

        FillStatistics(result);

        return result;
    }

    private static BenchmarkRound MeasureRound(
        ProductDocument document,
        int iteration,
        Stopwatch stopwatch)
    {
        long allocatedBefore =
            GC.GetAllocatedBytesForCurrentThread();

        stopwatch.Restart();

        ProductTreeNode? tree = document.GetTree();

        stopwatch.Stop();

        long allocatedAfter =
            GC.GetAllocatedBytesForCurrentThread();

        double treeDurationMs = stopwatch.Elapsed.TotalMilliseconds;

        var summary = ProductTreeSummary.Calculate(tree);

        tree = null;

        return new BenchmarkRound
        {
            Iteration = iteration,
            TreeDurationMs = treeDurationMs,
            AllocatedBytes = allocatedAfter - allocatedBefore,
            TotalManagedMemoryBytes = GC.GetTotalMemory(false),
            Gen0Collections = GC.CollectionCount(0),
            Gen1Collections = GC.CollectionCount(1),
            Gen2Collections = GC.CollectionCount(2),
            ClientPrivateBytes = GetClientPrivateBytes(),
            TotalNodeCount = summary.TotalNodeCount,
            LeafNodeCount = summary.LeafNodeCount,
            BranchNodeCount = summary.BranchNodeCount,
            MaxDepth = summary.MaxDepth,
            MaxChildCount = summary.MaxChildCount,
            UniquePartNumberCount = summary.UniquePartNumberCount,
            Signature = summary.Signature,
        };
    }

    private static void FillStatistics(BenchmarkScenarioResult result)
    {
        result.TreeDuration = Describe(
            result.Rounds
                .Select(round => round.TreeDurationMs)
                .ToArray());

        result.AllocatedBytes = Describe(
            result.Rounds
                .Select(round => (double)round.AllocatedBytes)
                .ToArray());

        var connectValues = result.Rounds
            .Where(round => round.ConnectDurationMs.HasValue)
            .Select(round => round.ConnectDurationMs!.Value)
            .ToArray();

        var totalValues = result.Rounds
            .Where(round => round.TotalDurationMs.HasValue)
            .Select(round => round.TotalDurationMs!.Value)
            .ToArray();

        result.ConnectDuration = Describe(connectValues);
        result.TotalDuration = Describe(totalValues);
    }

    private static BenchmarkStatistics Describe(double[] values)
    {
        if (values.Length == 0)
        {
            return new BenchmarkStatistics();
        }

        var sorted = values.OrderBy(value => value).ToArray();

        double median = sorted.Length % 2 == 1
            ? sorted[sorted.Length / 2]
            : (sorted[(sorted.Length / 2) - 1]
                + sorted[sorted.Length / 2]) / 2.0;

        return new BenchmarkStatistics
        {
            Count = sorted.Length,
            Min = sorted[0],
            Median = median,
            Max = sorted[^1],
            Mean = sorted.Average(),
        };
    }

    private static BenchmarkConsistency BuildConsistency(
        BenchmarkReport report)
    {
        int totalRounds = report.Scenarios.Sum(
            scenario => scenario.Rounds.Count);

        if (totalRounds == 0)
        {
            return new BenchmarkConsistency
            {
                SignaturesMatchAcrossRounds = false,
                ScenarioTreesMatch = false,
                ComparisonValid = false,
                DistinctSignatureCount = 0,
                Note = "No round completed. " +
                      "The timing comparison is not valid.",
            };
        }

        var signatures = report.Scenarios
            .SelectMany(scenario => scenario.Rounds)
            .Select(round => round.Signature)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        bool matchAcrossRounds = signatures.Length <= 1;

        bool scenarioTreesMatch = true;

        if (report.Scenarios.Count > 1)
        {
            var perScenario = report.Scenarios
                .Select(scenario => scenario.Rounds
                    .Select(round => round.Signature)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(signature => signature, StringComparer.Ordinal)
                    .ToArray())
                .ToArray();

            scenarioTreesMatch = perScenario
                .Select(set => string.Join("|", set))
                .Distinct(StringComparer.Ordinal)
                .Count() == 1;
        }

        bool comparisonValid = matchAcrossRounds && scenarioTreesMatch;

        return new BenchmarkConsistency
        {
            SignaturesMatchAcrossRounds = matchAcrossRounds,
            ScenarioTreesMatch = scenarioTreesMatch,
            ComparisonValid = comparisonValid,
            DistinctSignatureCount = signatures.Length,
            Note = comparisonValid
                ? report.Scenarios.Count > 1
                    ? "Every round of every scenario produced the " +
                      "same tree. The timing comparison is valid."
                    : "Every round of the executed scenario produced " +
                      "the same tree. The timing comparison is valid " +
                      "for that scenario."
                : "The produced trees differ. " +
                  "The timing comparison is not valid.",
        };
    }

    private static BenchmarkEnvironment BuildEnvironment(
        CatiaApplication application)
    {
        string path = string.Empty;

        try
        {
            path = application.Path;
        }
        catch (Exception)
        {
            // The environment stays usable without the install path.
        }

        string executable = string.Empty;

        try
        {
            executable = Path.GetFileName(application.FullName);
        }
        catch (Exception)
        {
            // The environment stays usable without the executable name.
        }

        return new BenchmarkEnvironment
        {
            GeneratedAtUtc = DateTime.UtcNow.ToString(
                "yyyy-MM-ddTHH:mm:ssZ",
                CultureInfo.InvariantCulture),
            GeneratedAtLocal = DateTime.Now.ToString(
                "yyyy-MM-ddTHH:mm:ssK",
                CultureInfo.InvariantCulture),
            Commit = ReadCommit(),
            BuildSdkVersion = ReadBuildSdkVersion(),
            RuntimeDescription = RuntimeInformation.FrameworkDescription,
            RuntimeIdentifier = RuntimeInformation.RuntimeIdentifier,
            ProcessArchitecture =
                RuntimeInformation.ProcessArchitecture.ToString(),
            OSArchitecture =
                RuntimeInformation.OSArchitecture.ToString(),
            OSDescription = RuntimeInformation.OSDescription,
            CatiaCaption = SafeRead(() => application.Caption),
            CatiaRelease = ExtractRelease(path),
            CatiaExecutableName = executable,
            ActiveDocumentType = "CATProduct",
            MonitoredProcess = ClientProcessName,
            CatiaProcessMemoryMeasured = false,
        };
    }

    private static string SafeRead(Func<string> read)
    {
        try
        {
            return read();
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static string ExtractRelease(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "unknown";
        }

        Match match = Regex.Match(
            path,
            @"(?i)\bB\d+[A-Z]?\b",
            RegexOptions.CultureInvariant);

        return match.Success ? match.Value.ToUpperInvariant() : "unknown";
    }

    private static string ReadBuildSdkVersion()
    {
        string? version = typeof(BenchmarkRunner).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute =>
                attribute.Key == "BuildSdkVersion")
            ?.Value;

        return string.IsNullOrWhiteSpace(version)
            ? "unknown"
            : version;
    }

    private static string ReadCommit()
    {
        try
        {
            var startInfo = new ProcessStartInfo("git")
            {
                Arguments = "rev-parse --short HEAD",
                WorkingDirectory = RepositoryLocator.FindRoot(),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using Process? process = Process.Start(startInfo);

            if (process is null)
            {
                return "unavailable";
            }

            string output = process.StandardOutput
                .ReadToEnd()
                .Trim();

            process.WaitForExit(5000);

            if (process.ExitCode == 0 && output.Length > 0)
            {
                return output;
            }

            return "unavailable (not a git repository)";
        }
        catch (Exception)
        {
            return "unavailable";
        }
    }

    private static long GetClientPrivateBytes()
    {
        using Process process = Process.GetCurrentProcess();

        process.Refresh();

        return process.PrivateMemorySize64;
    }

    private static string Describe(Exception exception)
    {
        var builder = new System.Text.StringBuilder();

        builder
            .Append(exception.GetType().Name)
            .Append(": ")
            .Append(exception.Message);

        if (exception is COMException comException)
        {
            builder
                .Append(" (HRESULT 0x")
                .Append(
                    comException.HResult
                        .ToString("X8", CultureInfo.InvariantCulture))
                .Append(')');
        }

        if (exception.InnerException is not null)
        {
            builder
                .Append(" -> ")
                .Append(Describe(exception.InnerException));
        }

        return builder.ToString();
    }

    private static void WriteRound(
        BenchmarkScenarioResult scenario,
        BenchmarkRound round)
    {
        Console.WriteLine(
            string.Format(
                CultureInfo.InvariantCulture,
                "  [{0}] {1,-2} tree {2,9:F2} ms | alloc {3,10} B | " +
                "nodes {4,6} | leaves {5,6} | depth {6,3} | " +
                "managed {7,12} B | private {8,12} B",
                scenario.Name,
                round.Iteration,
                round.TreeDurationMs,
                round.AllocatedBytes,
                round.TotalNodeCount,
                round.LeafNodeCount,
                round.MaxDepth,
                round.TotalManagedMemoryBytes,
                round.ClientPrivateBytes));
    }

    private static void WriteSummary(
        BenchmarkReport report,
        IReadOnlyList<string> paths)
    {
        Console.WriteLine();
        Console.WriteLine("Environment");

        WriteValue("Generated at (UTC)", report.Environment.GeneratedAtUtc);
        WriteValue("Commit", report.Environment.Commit);
        WriteValue("Build SDK", report.Environment.BuildSdkVersion);
        WriteValue("Runtime", report.Environment.RuntimeDescription);
        WriteValue(
            "Process architecture",
            report.Environment.ProcessArchitecture);
        WriteValue(
            "CATIA",
            $"{report.Environment.CatiaCaption} " +
            $"({report.Environment.CatiaRelease}, " +
            $"{report.Environment.CatiaExecutableName})");
        WriteValue("Active document type", report.Environment.ActiveDocumentType);
        WriteValue("Monitored process", report.Environment.MonitoredProcess);
        WriteValue(
            "CATIA process memory measured",
            report.Environment.CatiaProcessMemoryMeasured
                ? "yes"
                : "no (client process only)");

        foreach (var scenario in report.Scenarios)
        {
            Console.WriteLine();
            Console.WriteLine(
                $"Scenario {scenario.Name} - {scenario.Description}");

            WriteValue(
                "GetTree ms",
                Format(scenario.TreeDuration));

            WriteValue(
                "Allocated bytes",
                FormatBytes(scenario.AllocatedBytes));

            if (scenario.ConnectDuration.Count > 0)
            {
                WriteValue(
                    "Connect ms",
                    Format(scenario.ConnectDuration));

                WriteValue(
                    "Total round ms",
                    Format(scenario.TotalDuration));
            }
        }

        Console.WriteLine();
        Console.WriteLine("Consistency");

        WriteValue(
            "Distinct signatures",
            report.Consistency.DistinctSignatureCount.ToString(
                CultureInfo.InvariantCulture));

        WriteValue(
            "Comparison valid",
            report.Consistency.ComparisonValid ? "yes" : "no");

        WriteValue("Note", report.Consistency.Note);

        Console.WriteLine();
        Console.WriteLine("Report");

        foreach (string path in paths)
        {
            Console.WriteLine($"  {path}");
        }
    }

    private static string Format(BenchmarkStatistics statistics)
    {
        if (statistics.Count == 0)
        {
            return "n/a";
        }

        return string.Format(
            CultureInfo.InvariantCulture,
            "median {0:F2} | min {1:F2} | max {2:F2} | mean {3:F2}",
            statistics.Median,
            statistics.Min,
            statistics.Max,
            statistics.Mean);
    }

    private static string FormatBytes(BenchmarkStatistics statistics)
    {
        if (statistics.Count == 0)
        {
            return "n/a";
        }

        return string.Format(
            CultureInfo.InvariantCulture,
            "median {0:N0} | min {1:N0} | max {2:N0} | mean {3:N0}",
            statistics.Median,
            statistics.Min,
            statistics.Max,
            statistics.Mean);
    }

    private static void WriteValue(string name, string value)
    {
        Console.WriteLine($"  {name,-26}: {value}");
    }
}
