namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Locates the repository root from the running application.
/// </summary>
internal static class RepositoryLocator
{
    private const string SolutionFileName = "CadBridge.slnx";

    /// <summary>
    /// Finds the repository root directory.
    /// Falls back to the current directory when the solution file is not found.
    /// </summary>
    internal static string FindRoot()
    {
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(
                directory.FullName,
                SolutionFileName)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
