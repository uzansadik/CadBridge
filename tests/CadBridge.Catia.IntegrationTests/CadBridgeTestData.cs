namespace CadBridge.Catia.IntegrationTests;

/// <summary>
/// Resolves the folder that holds the CAD files the integration tests
/// work with. The folder is not part of the repository. It is taken
/// from the <c>CADBRIDGE_TEST_DATA</c> environment variable and falls
/// back to the <c>cad</c> folder of the repository root.
/// </summary>
internal static class CadBridgeTestData
{
    /// <summary>
    /// The name of the environment variable that points at the folder.
    /// </summary>
    internal const string Variable = "CADBRIDGE_TEST_DATA";

    /// <summary>
    /// Gets the folder that holds the CAD test files.
    /// </summary>
    internal static string Folder
    {
        get
        {
            string? configured = Environment.GetEnvironmentVariable(Variable);

            if (!string.IsNullOrWhiteSpace(configured))
            {
                return Path.GetFullPath(configured);
            }

            return Path.Combine(FindRepositoryRoot(), "cad");
        }
    }

    /// <summary>
    /// Gets the full path of a CAD test file.
    /// </summary>
    /// <param name="name">The file name, for example "Box.CATPart".</param>
    public static string PathOf(string name)
    {
        return Path.Combine(Folder, name);
    }

    /// <summary>
    /// Checks that a CAD test file exists and returns its path.
    /// </summary>
    /// <param name="name">The file name, for example "Box.CATPart".</param>
    /// <exception cref="InvalidOperationException">
    /// The file is not there. The message says where it was expected.
    /// </exception>
    public static string Require(string name)
    {
        string path = PathOf(name);

        if (!File.Exists(path))
        {
            throw new InvalidOperationException(
                $"The CAD test file '{name}' is expected in '{Folder}'. " +
                $"Set the {Variable} environment variable to the folder " +
                "that holds it.");
        }

        return path;
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(
                directory.FullName,
                "CadBridge.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return AppContext.BaseDirectory;
    }
}
