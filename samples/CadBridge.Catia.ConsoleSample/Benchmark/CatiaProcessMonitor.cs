using System.Diagnostics;

namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Observes the memory of the CATIA process.
/// The process is resolved from the executable path that the
/// live CATIA session reports, so no process name is guessed.
/// </summary>
internal sealed class CatiaProcessMonitor : IDisposable
{
    private readonly Process? _process;

    private CatiaProcessMonitor(
        string processName,
        Process? process,
        string unavailableReason)
    {
        ProcessName = processName;
        UnavailableReason = unavailableReason;

        _process = process;
    }

    /// <summary>
    /// Gets the observed process name.
    /// </summary>
    internal string ProcessName { get; }

    /// <summary>
    /// Gets whether the CATIA process could be resolved.
    /// </summary>
    internal bool IsAvailable => _process is not null;

    /// <summary>
    /// Gets the reason the CATIA process is not observed.
    /// </summary>
    internal string UnavailableReason { get; }

    /// <summary>
    /// Resolves the CATIA process from the executable path
    /// reported by the running session.
    /// </summary>
    internal static CatiaProcessMonitor Resolve(string executablePath)
    {
        if (string.IsNullOrWhiteSpace(executablePath))
        {
            return new CatiaProcessMonitor(
                "unknown",
                null,
                "The CATIA executable path is not available.");
        }

        string processName = Path.GetFileNameWithoutExtension(
            executablePath);

        Process[] candidates;

        try
        {
            candidates = Process.GetProcessesByName(processName);
        }
        catch (Exception ex)
        {
            return new CatiaProcessMonitor(
                processName,
                null,
                $"The process list could not be read. {ex.Message}");
        }

        if (candidates.Length == 0)
        {
            return new CatiaProcessMonitor(
                processName,
                null,
                $"No running process named '{processName}' was found.");
        }

        Process? matched = null;

        foreach (var candidate in candidates)
        {
            if (MatchesExecutable(candidate, executablePath))
            {
                matched = candidate;

                continue;
            }

            candidate.Dispose();
        }

        if (matched is not null)
        {
            return new CatiaProcessMonitor(processName, matched, string.Empty);
        }

        if (candidates.Length == 1)
        {
            return new CatiaProcessMonitor(
                processName,
                candidates[0],
                string.Empty);
        }

        foreach (var candidate in candidates)
        {
            candidate.Dispose();
        }

        return new CatiaProcessMonitor(
            processName,
            null,
            $"More than one process named '{processName}' is running " +
            "and none of them matched the executable path.");
    }

    /// <summary>
    /// Gets the private bytes of the CATIA process.
    /// </summary>
    internal long GetPrivateBytes()
    {
        if (_process is null)
        {
            return 0;
        }

        try
        {
            _process.Refresh();

            return _process.PrivateMemorySize64;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    /// <summary>
    /// Gets the working set of the CATIA process.
    /// </summary>
    internal long GetWorkingSetBytes()
    {
        if (_process is null)
        {
            return 0;
        }

        try
        {
            _process.Refresh();

            return _process.WorkingSet64;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    public void Dispose()
    {
        _process?.Dispose();
    }

    private static bool MatchesExecutable(
        Process candidate,
        string executablePath)
    {
        try
        {
            string? path = candidate.MainModule?.FileName;

            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            return string.Equals(
                path,
                executablePath,
                StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }
}
