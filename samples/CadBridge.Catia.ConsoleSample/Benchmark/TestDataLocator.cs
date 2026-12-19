namespace CadBridge.Catia.ConsoleSample.Benchmark;

/// <summary>
/// Locates the CAD files the demos work with. The folder is not part
/// of the repository. It is taken from the <c>CADBRIDGE_TEST_DATA</c>
/// environment variable and falls back to the <c>cad</c> folder of the
/// repository root.
/// </summary>
internal static class TestDataLocator
{
    internal const string Variable = "CADBRIDGE_TEST_DATA";

    /// <summary>
    /// Gets the full path of a CAD file.
    /// </summary>
    /// <param name="name">The file name, for example "Box.CATPart".</param>
    internal static string PathOf(string name)
    {
        return Path.Combine(Folder(), name);
    }

    /// <summary>
    /// Checks whether a CAD file is available.
    /// </summary>
    /// <param name="name">The file name, for example "Box.CATPart".</param>
    internal static bool Has(string name)
    {
        return File.Exists(PathOf(name));
    }

    private static string Folder()
    {
        string? configured = Environment.GetEnvironmentVariable(Variable);

        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Path.GetFullPath(configured);
        }

        return Path.Combine(RepositoryLocator.FindRoot(), "cad");
    }
}
