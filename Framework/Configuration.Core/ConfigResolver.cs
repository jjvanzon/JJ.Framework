namespace JJ.Framework.Configuration.Core;

internal static class ConfigResolver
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
            // These are equal to DllConfigFileName, 
            // except in environments where GetEntryAssembly() returns null.
            // Adding them here fixes .NET4x runs in NCrunch and VS Test Explorer.
            // (For other cases call SupportedConfigFilePaths.Add).
            "testhost.dll.config",
            "nCrunch.TaskRunner.DotNetCore.20.x64.dll.config"
        }.Where(FilledIn).Distinct().ToList()!;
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
        return new Exception(
            $"Config section '{sectionName}' not found in {source}. " +
            "(Only a direct child element under the root is supported.)");
    }

    public static Exception NewNotFoundException(string sectionName)
    {
        string source = $"any of the files: {FormatSupportedFilePaths()} " +
                        $"in folder: {CurrentDirectory}";

        return NewNotFoundException(sectionName, source);
    }

    #region Section Name Helpers

    private static readonly CultureInfo _culture = GetCultureInfo("en-US");

    public static void AssertSectionName(string sectionName)
    {
        if (!Has(sectionName)) 
            throw new Exception($"No {nameof(sectionName)}.");
    }

    /// <inheritdoc cref="_getsectionname" />
    public static string GetSectionName<TConfig>()
    {
        Assembly assembly = typeof(TConfig).Assembly;
        return GetSectionName(assembly);
    }

    /// <inheritdoc cref="_getsectionname" />
    public static string GetSectionName(Assembly assembly)
    {
        var name = assembly.NotNull().GetName().Name;

        if (!Has(name))
            throw new Exception("Assembly has no name."); // ncrunch: no coverage

        return name.ToLower(_culture);
    }
    #endregion

    #region File Path Helpers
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
        => Join(", ", SupportedConfigFilePaths.ToArray().Select(FormatSupportedFilePath));

    private static string FormatSupportedFilePath(string filePath)
    {
        bool exists = false;
        bool error = false;
        try
        {
            exists = Exists(filePath);
        }
        // ncrunch: no coverage start
        catch
        {
            error = true;
        }
        // ncrunch: no coverage end

        string existsPart = exists ? "exists" : "missing";
        string errorPart  = error  ? "error"  : "";
        var flags = new [] { existsPart, errorPart }.Where(FilledIn);

        return $"{filePath} ({Join(", ", flags)})";
    }
    #endregion
}