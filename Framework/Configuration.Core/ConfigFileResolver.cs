namespace JJ.Framework.Configuration.Core;

internal static class ConfigFileResolver
{
    /// <inheritdoc cref="_supportedconfigfilepaths" />
    public static IList<string> SupportedConfigFilePaths 
    { 
        get; 
        set => field = value.NotNull(); 
    } = InitSupportedConfigFilePaths();

    private static List<string> InitSupportedConfigFilePaths()
    {
        return new[]
        {
            TryGetDllConfigFileName(),
            "app.config",
            "web.config",
            "testhost.dll.config",
            "nCrunch.TaskRunner.DotNetCore.20.x64.dll.config"
        }.Where(FilledIn).ToList()!;
    }

    /// <inheritdoc cref="_getconfigfilepath"/>
    public static string GetConfigFilePath()
    {
        string? fileName = TryGetConfigFilePath();
        if (Has(fileName))
        {
            return fileName;
        }

        throw new Exception(
            $"No config file found with expected file names " +
            $"{FormatSupportedFilePaths()} " +
            $"in folder: {CurrentDirectory}");
    }

    /// <inheritdoc cref="_trygetconfigfilepath"/>
    public static string? TryGetConfigFilePath()
    {
        foreach (string fileName in SupportedConfigFilePaths.ToArray())
        {
            if (Exists(fileName))
                return fileName;
        }

        return null;
    }

    public static Exception NewNotFoundException(string sectionName, string source)
    {
        return new Exception($"Config section '{sectionName}' not found in {source}.");
    }

    public static Exception NewNotFoundException(string sectionName)
    {
        return new Exception(
            $"Config section '{sectionName}' not found in any of the files " +
            $"{FormatSupportedFilePaths()} " +
            $"in folder: {CurrentDirectory}");
    }


    /// <summary> {YourProjectName}.dll.config </summary>
    private static string? TryGetDllConfigFileName()
    {
        string? entryAssemblyName = GetEntryAssembly()?.GetName().Name;
        if (Has(entryAssemblyName))
        // ncrunch: no coverage start
        {
            return $"{entryAssemblyName}.dll.config"; 
        }
        return null;
        // ncrunch: no coverage end
    }

    private static string FormatSupportedFilePaths() 
        => Join(", ", SupportedConfigFilePaths.ToArray().Select(x => "'" + x + "'" ));
}