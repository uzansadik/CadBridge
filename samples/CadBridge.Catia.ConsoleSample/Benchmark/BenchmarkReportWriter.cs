using System.Globalization;
using System.Text;
using System.Text.Json;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Writes the benchmark report to disk.
/// The output contains no document names, no file paths
/// and no other customer data.
/// </summary>
internal static class BenchmarkReportWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <summary>
    /// Writes the JSON and CSV report files.
    /// </summary>
    /// <returns>The written file paths.</returns>
    internal static IReadOnlyList<string> Write(
        BenchmarkReport report,
        string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);

        string fileName = BuildFileName(report);

        string jsonPath = Path.Combine(
            outputDirectory,
            fileName + ".json");

        string csvPath = Path.Combine(
            outputDirectory,
            fileName + ".csv");

        File.WriteAllText(
            jsonPath,
            JsonSerializer.Serialize(report, JsonOptions),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        File.WriteAllText(
            csvPath,
            BuildCsv(report),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        return [jsonPath, csvPath];
    }

    private static string BuildFileName(BenchmarkReport report)
    {
        string stamp = report.Environment.GeneratedAtUtc;

        var builder = new StringBuilder("benchmark-");

        foreach (char character in stamp)
        {
            builder.Append(
                char.IsLetterOrDigit(character)
                    ? character
                    : '-');
        }

        return builder.ToString();
    }

    private static string BuildCsv(BenchmarkReport report)
    {
        var builder = new StringBuilder();

        builder.AppendLine(
            "Scenario,Iteration,TreeDurationMs,ConnectDurationMs," +
            "TotalDurationMs,AllocatedBytes,TotalManagedMemoryBytes," +
            "Gen0Collections,Gen1Collections,Gen2Collections," +
            "ClientPrivateBytes,CatiaPrivateBytes,CatiaWorkingSetBytes," +
            "TrackedReferencesAdded,TrackedReferenceCount," +
            "DeadReferenceCount,CompactionCount," +
            "TotalNodeCount,LeafNodeCount," +
            "BranchNodeCount,MaxDepth,MaxChildCount," +
            "UniquePartNumberCount,Signature");

        foreach (var scenario in report.Scenarios)
        {
            foreach (var round in scenario.Rounds)
            {
                builder
                    .Append(scenario.Name).Append(',')
                    .Append(round.Iteration).Append(',')
                    .Append(Format(round.TreeDurationMs)).Append(',')
                    .Append(Format(round.ConnectDurationMs)).Append(',')
                    .Append(Format(round.TotalDurationMs)).Append(',')
                    .Append(round.AllocatedBytes).Append(',')
                    .Append(round.TotalManagedMemoryBytes).Append(',')
                    .Append(round.Gen0Collections).Append(',')
                    .Append(round.Gen1Collections).Append(',')
                    .Append(round.Gen2Collections).Append(',')
                    .Append(round.ClientPrivateBytes).Append(',')
                    .Append(round.CatiaPrivateBytes).Append(',')
                    .Append(round.CatiaWorkingSetBytes).Append(',')
                    .Append(round.TrackedReferencesAdded).Append(',')
                    .Append(round.TrackedReferenceCount).Append(',')
                    .Append(round.DeadReferenceCount).Append(',')
                    .Append(round.CompactionCount).Append(',')
                    .Append(round.TotalNodeCount).Append(',')
                    .Append(round.LeafNodeCount).Append(',')
                    .Append(round.BranchNodeCount).Append(',')
                    .Append(round.MaxDepth).Append(',')
                    .Append(round.MaxChildCount).Append(',')
                    .Append(round.UniquePartNumberCount).Append(',')
                    .Append(round.Signature)
                    .AppendLine();
            }
        }

        return builder.ToString();
    }

    private static string Format(double value)
    {
        return value.ToString("F4", CultureInfo.InvariantCulture);
    }

    private static string Format(double? value)
    {
        return value.HasValue
            ? Format(value.Value)
            : string.Empty;
    }
}
