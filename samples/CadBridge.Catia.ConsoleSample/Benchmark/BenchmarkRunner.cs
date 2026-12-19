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
            $"  Profiled rounds  : {options.ProfileIterations}");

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
            var productDocument = ResolveProductDocument(
                application,
                out string reason);

            if (productDocument is null)
            {
                Console.Error.WriteLine(reason);

                return 3;
            }

            using var catiaProcess = CatiaProcessMonitor.Resolve(
                SafeRead(() => application.FullName));

            var report = new BenchmarkReport
            {
                Environment = BuildEnvironment(
                    application,
                    catiaProcess,
                    productDocument.DocumentType),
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

            bool failed = false;

            if (options.RunsBenchmark)
            {
                if (options.RunsScenarioA)
                {
                    failed = !TryRunScenario(
                        () => RunScenarioA(
                            productDocument,
                            options,
                            catiaProcess),
                        report,
                        "A");
                }

                if (options.RunsScenarioB)
                {
                    failed |= !TryRunScenario(
                        () => RunScenarioB(options, catiaProcess),
                        report,
                        "B");
                }

                report.Consistency = BuildConsistency(report);
            }
            else
            {
                report.Consistency = new BenchmarkConsistency
                {
                    SignaturesMatchAcrossRounds = false,
                    ScenarioTreesMatch = false,
                    ComparisonValid = false,
                    DistinctSignatureCount = 0,
                    Note = "No timing scenario ran. " +
                          "The timing comparison was not evaluated.",
                };
            }

            if (options.RunsProfile)
            {
                report.Profile = RunProfile(
                    productDocument,
                    options);
            }

            var paths = BenchmarkReportWriter.Write(
                report,
                options.OutputDirectory);

            WriteSummary(report, paths);

            if (failed)
            {
                return 6;
            }

            if (options.RunsBenchmark
                && !report.Consistency.ComparisonValid)
            {
                return 5;
            }

            return 0;
        }
    }

    /// <summary>
    /// Probes the active document guard paths.
    /// The guard logic is always checked against an open non product
    /// document without changing the CATIA session.
    /// When <paramref name="activate"/> is true the non product document
    /// is activated temporarily so that the active document guard runs
    /// end to end. The original active document is restored afterwards.
    /// </summary>
    internal static int RunDocumentProbe(bool activate)
    {
        Console.WriteLine(
            "CadBridge.Catia document guard probe");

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
            Document original;

            try
            {
                original = application.ActiveDocument;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "There is no active document.");

                Console.WriteLine(Describe(ex));

                Console.WriteLine(
                    "PROBE PASSED: the guard rejects a missing " +
                    "active document.");

                return 0;
            }

            Console.WriteLine(
                $"  Active document      : {original.Name}");

            Console.WriteLine(
                $"  Document type        : {original.DocumentType}");

            Console.WriteLine(
                $"  Is product document  : {original.IsProductDocument()}");

            Console.WriteLine(
                $"  Is assembly document : {original.IsAssemblyDocument()}");

            Document? nonProduct = null;

            foreach (var candidate in application.Documents)
            {
                if (!candidate.IsAssemblyDocument())
                {
                    nonProduct = candidate;

                    break;
                }
            }

            if (nonProduct is null)
            {
                Console.WriteLine(
                    "No non product document is open. " +
                    "The guard path could not be probed.");

                return 7;
            }

            Console.WriteLine(
                $"  Non product document : {nonProduct.Name}");

            Console.WriteLine(
                $"  Non product type     : {nonProduct.DocumentType}");

            Console.WriteLine(
                $"  Non product answers IsProductDocument: " +
                $"{nonProduct.IsProductDocument()}");

            var guarded = ResolveProductDocument(
                nonProduct,
                out string reason);

            if (guarded is not null)
            {
                Console.Error.WriteLine(
                    "PROBE FAILED: the guard accepted a " +
                    "non CATProduct document.");

                return 7;
            }

            Console.WriteLine($"  Guard response       : {reason}");

            Console.WriteLine(
                "PROBE PASSED: the guard rejects a non CATProduct " +
                "document.");

            if (!activate)
            {
                return 0;
            }

            try
            {
                nonProduct.Activate();

                var active = application.ActiveDocument;

                Console.WriteLine(
                    $"  Active document now  : {active.Name} " +
                    $"({active.DocumentType})");

                if (active.IsAssemblyDocument())
                {
                    Console.WriteLine(
                        "  NOTE: Activate() did not change the active " +
                        "document. The open documents have no window.");

                    return ProbeWithTemporaryDocument(application, original);
                }

                var resolved = ResolveProductDocument(
                    application,
                    out string activeReason);

                if (resolved is not null)
                {
                    Console.Error.WriteLine(
                        "PROBE FAILED: the active document guard " +
                        $"accepted '{active.Name}' " +
                        $"(type {active.DocumentType}).");

                    return 7;
                }

                Console.WriteLine(
                    $"  Active document guard: {activeReason}");

                Console.WriteLine(
                    "PROBE PASSED: the active document guard rejects " +
                    "a non CATProduct document.");

                return 0;
            }
            finally
            {
                original.Activate();

                Console.WriteLine(
                    $"  Restored active document: {original.Name}");
            }
        }
    }

    /// <summary>
    /// Resolves the active document as a product document.
    /// Returns null and a reason when the active document is not usable.
    /// </summary>
    internal static ProductDocument? ResolveProductDocument(
        CatiaApplication application,
        out string reason)
    {
        Document document;

        try
        {
            document = application.ActiveDocument;
        }
        catch (Exception ex)
        {
            reason =
                "There is no active document. " +
                "Open the assembly to measure and run again. " +
                Describe(ex);

            return null;
        }

        return ResolveProductDocument(document, out reason);
    }

    /// <summary>
    /// Creates a temporary non product document so that the active
    /// document guard runs end to end, then removes it again.
    /// The document is never saved and CATIA stays open.
    /// </summary>
    private static int ProbeWithTemporaryDocument(
        CatiaApplication application,
        Document original)
    {
        Document? temporary = null;

        bool alerts = application.DisplayFileAlerts;

        try
        {
            temporary = application.Documents.Add("Part");

            Console.WriteLine(
                $"  Temporary document   : {temporary.Name} " +
                $"({temporary.DocumentType})");

            var active = application.ActiveDocument;

            Console.WriteLine(
                $"  Active document now  : {active.Name} " +
                $"({active.DocumentType})");

            var resolved = ResolveProductDocument(
                application,
                out string reason);

            if (resolved is not null)
            {
                Console.Error.WriteLine(
                    "PROBE FAILED: the active document guard " +
                    $"accepted '{active.Name}'.");

                return 7;
            }

            Console.WriteLine($"  Guard response       : {reason}");

            Console.WriteLine(
                "PROBE PASSED: the active document guard rejects " +
                "a non CATProduct document.");

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(
                "The temporary document could not be created.");

            Console.Error.WriteLine(Describe(ex));

            return 8;
        }
        finally
        {
            if (temporary is not null)
            {
                try
                {
                    application.DisplayFileAlerts = false;

                    temporary.Close();

                    Console.WriteLine(
                        $"  Closed the temporary document: {temporary.Name}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(
                        "The temporary document could not be closed.");

                    Console.Error.WriteLine(Describe(ex));
                }
                finally
                {
                    application.DisplayFileAlerts = alerts;
                }
            }

            try
            {
                original.Activate();
            }
            catch (Exception)
            {
                // The original document stays active when it was closed.
            }
        }
    }

    /// <summary>
    /// Applies the document type guard to a document.
    /// Returns null and a reason when the document is not usable.
    /// </summary>
    internal static ProductDocument? ResolveProductDocument(
        Document document,
        out string reason)
    {
        if (!document.IsAssemblyDocument())
        {
            reason =
                $"The active document is not a CATProduct " +
                $"(type '{document.DocumentType}'). " +
                "Open the assembly to measure and run again.";

            return null;
        }

        reason = string.Empty;

        return document.AsProductDocument();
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
        BenchmarkOptions options,
        CatiaProcessMonitor catiaProcess)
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
                stopwatch,
                catiaProcess);

            result.Rounds.Add(round);

            WriteRound(result, round);
        }

        FillStatistics(result);

        return result;
    }

    private static BenchmarkScenarioResult RunScenarioB(
        BenchmarkOptions options,
        CatiaProcessMonitor catiaProcess)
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
                var warmupDocument = ResolveProductDocument(
                    warmupApplication,
                    out string warmupReason);

                if (warmupDocument is null)
                {
                    throw new InvalidOperationException(warmupReason);
                }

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

                var document = ResolveProductDocument(
                    application,
                    out string reason);

                if (document is null)
                {
                    throw new InvalidOperationException(reason);
                }

                round = MeasureRound(
                    document,
                    iteration,
                    stopwatch,
                    catiaProcess);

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
        Stopwatch stopwatch,
        CatiaProcessMonitor catiaProcess)
    {
        var statisticsBefore = document.SessionStatistics;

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

        var statisticsAfter = document.SessionStatistics;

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
            CatiaPrivateBytes = catiaProcess.GetPrivateBytes(),
            CatiaWorkingSetBytes = catiaProcess.GetWorkingSetBytes(),
            TrackedReferencesAdded =
                statisticsAfter.TotalTrackedCount
                - statisticsBefore.TotalTrackedCount,
            TrackedReferenceCount =
                statisticsAfter.TrackedReferenceCount,
            DeadReferenceCount = statisticsAfter.DeadReferenceCount,
            CompactionCount = statisticsAfter.CompactionCount,
            TotalNodeCount = summary.TotalNodeCount,
            LeafNodeCount = summary.LeafNodeCount,
            BranchNodeCount = summary.BranchNodeCount,
            MaxDepth = summary.MaxDepth,
            MaxChildCount = summary.MaxChildCount,
            UniquePartNumberCount = summary.UniquePartNumberCount,
            Signature = summary.Signature,
        };
    }

    private static BenchmarkProfile RunProfile(
        ProductDocument document,
        BenchmarkOptions options)
    {
        Console.WriteLine();
        Console.WriteLine(
            "Profiling the COM calls of the product tree.");

        for (int i = 0; i < options.WarmupIterations; i++)
        {
            var warmup = ProductTreeProfiler.Profile(
                document.Product);

            _ = warmup.Summary;
        }

        var profiler = new CallProfiler();

        var signatures = new List<string>();

        int nodeCount = 0;
        double totalDuration = 0;

        for (int round = 1;
            round <= options.ProfileIterations;
            round++)
        {
            long callsBefore = profiler.CallCount;

            double callMsBefore = profiler.TotalDurationMs;

            var result = ProductTreeProfiler.Profile(
                document.Product,
                profiler);

            signatures.Add(result.Summary.Signature);

            nodeCount = result.NodeCount;

            totalDuration += result.DurationMs;

            long calls = profiler.CallCount - callsBefore;

            double callMs = profiler.TotalDurationMs - callMsBefore;

            Console.WriteLine(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "  round {0} traversal {1:F2} ms | calls {2} | " +
                    "call time {3:F2} ms | other {4:F2} ms",
                    round,
                    result.DurationMs,
                    calls,
                    callMs,
                    result.DurationMs - callMs));
        }

        double rounds = options.ProfileIterations;

        var entries = profiler.ToEntries();

        foreach (var entry in entries)
        {
            entry.CallCount = (long)Math.Round(
                entry.CallCount / rounds,
                MidpointRounding.AwayFromZero);

            entry.TotalDurationMs /= rounds;

            entry.AverageDurationMs /= rounds;
        }

        double duration = totalDuration / rounds;

        double callDuration = profiler.TotalDurationMs / rounds;

        bool signaturesMatch = signatures
            .Distinct(StringComparer.Ordinal)
            .Count() == 1;

        return new BenchmarkProfile
        {
            Rounds = options.ProfileIterations,
            NodeCount = nodeCount,
            DurationMs = duration,
            CallDurationMs = callDuration,
            UnattributedDurationMs = duration - callDuration,
            CallCount = (long)Math.Round(
                profiler.CallCount / rounds,
                MidpointRounding.AwayFromZero),
            Entries = entries,
            Signature = signatures.Count > 0
                ? signatures[0]
                : string.Empty,
            Method =
                "The traversal uses the public API and performs the " +
                "same COM calls in the same order as the SDK " +
                "extractor. The signature " +
                (signaturesMatch
                    ? "is identical in every round."
                    : "differs between rounds.") +
                " The reported durations are averages of " +
                options.ProfileIterations + " rounds.",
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
        CatiaApplication application,
        CatiaProcessMonitor catiaProcess,
        string activeDocumentType)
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
            CatiaExecutableName = SafeRead(
                () => Path.GetFileName(application.FullName)),
            ActiveDocumentType = activeDocumentType,
            MonitoredProcess = ClientProcessName,
            CatiaProcessName = catiaProcess.ProcessName,
            CatiaProcessMemoryMeasured = catiaProcess.IsAvailable,
            CatiaProcessUnavailableReason =
                catiaProcess.UnavailableReason,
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
                "managed {7,12} B | private {8,12} B | " +
                "catia {9,12} B | refs {10,6} | dead {11,6}",
                scenario.Name,
                round.Iteration,
                round.TreeDurationMs,
                round.AllocatedBytes,
                round.TotalNodeCount,
                round.LeafNodeCount,
                round.MaxDepth,
                round.TotalManagedMemoryBytes,
                round.ClientPrivateBytes,
                round.CatiaPrivateBytes,
                round.TrackedReferenceCount,
                round.DeadReferenceCount));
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
                ? $"yes ({report.Environment.CatiaProcessName})"
                : $"no ({report.Environment.CatiaProcessUnavailableReason})");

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

            var last = scenario.Rounds.LastOrDefault();

            if (last is not null)
            {
                WriteValue(
                    "Tracked refs (last round)",
                    $"{last.TrackedReferenceCount} " +
                    $"(+{last.TrackedReferencesAdded} per round, " +
                    $"{last.DeadReferenceCount} collected, " +
                    $"{last.CompactionCount} compactions)");
            }
        }

        if (report.Profile is not null)
        {
            var profile = report.Profile;

            Console.WriteLine();
            Console.WriteLine(
                "COM call profile");

            WriteValue("Profiled rounds", profile.Rounds.ToString(
                CultureInfo.InvariantCulture));
            WriteValue("Nodes per round", profile.NodeCount.ToString(
                CultureInfo.InvariantCulture));
            WriteValue(
                "Traversal ms",
                profile.DurationMs.ToString("F2", CultureInfo.InvariantCulture));
            WriteValue(
                "COM call ms",
                profile.CallDurationMs.ToString("F2", CultureInfo.InvariantCulture));
            WriteValue(
                "Other ms",
                profile.UnattributedDurationMs.ToString("F2", CultureInfo.InvariantCulture));
            WriteValue("Calls per round", profile.CallCount.ToString(
                CultureInfo.InvariantCulture));

            foreach (var entry in profile.Entries)
            {
                WriteValue(
                    "  " + entry.Operation,
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "{0,8} calls | {1,10:F2} ms | {2,8:F3} ms avg | " +
                        "{3,6:F2} %",
                        entry.CallCount,
                        entry.TotalDurationMs,
                        entry.AverageDurationMs,
                        entry.Percent));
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
