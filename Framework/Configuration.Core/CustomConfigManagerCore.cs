#pragma warning disable IDE0060 // Unused parameter
// ReSharper disable UnusedParameter.Global
// ReSharper disable UnusedParameter.Local
// ReSharper disable UseSymbolAlias
// ReSharper disable MethodOverloadWithOptionalParameter

namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_customconfigmanagercore" />
public static class CustomConfigManagerCore
{
    private static readonly CultureInfo _culture = GetCultureInfo("en-US");
    private static readonly Dictionary<string, object> _cache = new();
    private static readonly Lock _lock = new();

    #region Classic AppSettings
    /// <inheritdoc cref="_appsettings" />
    public static readonly AppSettings AppSettings = new();
    #endregion

    #region Resolve Config File
    /// <inheritdoc cref="_supportedconfigfilepaths" />
    public static IList<string> SupportedConfigFilePaths
    { 
        get => ConfigResolver.SupportedConfigFilePaths; 
        set => ConfigResolver.SupportedConfigFilePaths = value;
    }

    /// <inheritdoc cref="_trygetconfigfilepath"/>
    public static string? TryGetConfigFilePath() => ConfigResolver.TryGetConfigFilePath();
    
    /// <inheritdoc cref="_getconfigfilepath"/>
    public static string GetConfigFilePath() => ConfigResolver.GetConfigFilePath();
    #endregion

    #region Get
    /// <inheritdoc cref="_getsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig GetSection<[Dyn(AllProps)]TConfig>() 
        where TConfig : class, new()
    {
        return GetSection<TConfig>(GetSectionName<TConfig>());
    }

    /// <inheritdoc cref="_getsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig GetSection<[Dyn(AllProps)]TConfig>(Assembly assembly) 
        where TConfig : class, new()
    {
        return GetSection<TConfig>(GetSectionName(assembly));
    }

    /// <inheritdoc cref="_getsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig GetSection<[Dyn(AllProps)]TConfig>(string sectionName) 
        where TConfig : class, new()
    {
        AssertSectionName(sectionName);

        lock (_lock)
        {
            if (_cache.TryGetValue(sectionName, out object? obj))
            {
                return (TConfig)obj;
            }
        }

        lock (_lock)
        {
            TConfig config = ConfigLoader.LoadConfig<TConfig>(sectionName);
            _cache[sectionName] = config;
            return config;
        }
    }
    #endregion

    #region TryGet
    /// <inheritdoc cref="_trygetsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig? TryGetSection<[Dyn(AllProps)]TConfig>() 
        where TConfig : class, new()
    {
        return TryGetSection<TConfig>(GetSectionName<TConfig>());
    }

    /// <inheritdoc cref="_trygetsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig? TryGetSection<[Dyn(AllProps)]TConfig>(Assembly assembly)
        where TConfig : class, new()
    {
        return TryGetSection<TConfig>(GetSectionName(assembly));
    }

    /// <inheritdoc cref="_trygetsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig? TryGetSection<[Dyn(AllProps)]TConfig>(string sectionName) 
        where TConfig : class, new()
    {
        AssertSectionName(sectionName);

        lock (_lock)
        {
            if (_cache.TryGetValue(sectionName, out object? obj))
            {
                return (TConfig)obj;
            }
        }

        lock (_lock)
        {
            var config = ConfigLoader.TryLoadConfig<TConfig>(sectionName);
            if (config != null) 
            {
                _cache[sectionName] = config;
            }
            return config;
        }
    }
    #endregion

    #region Set Object
    /// <inheritdoc cref="_setsection" />
    public static void SetSection<TConfig>([NotNull] TConfig obj) 
        => SetSection(GetSectionName<TConfig>(), obj);

    /// <inheritdoc cref="_setsection" />
    public static void SetSection<TConfig>(Assembly assembly, [NotNull] TConfig obj) 
        => SetSection(GetSectionName(assembly), obj);

    /// <inheritdoc cref="_setsection" />
    public static void SetSection<TConfig>(string sectionName, [NotNull] TConfig obj)
    {
        ThrowIfNull(obj);
        AssertSectionName(sectionName);

        lock (_lock)
        {
            _cache[sectionName] = obj;
        }
    }
    #endregion

    #region SetSection from Data
    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string sectionName, string textOrFile)
        where TConfig : class, new()
    {
        TConfig obj = ConfigLoader.LoadConfig<TConfig>(sectionName, textOrFile);
        SetSection(sectionName, obj);
    }
    
    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(Assembly assembly, string textOrFile)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName(assembly), textOrFile);

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string textOrFile)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName<TConfig>(), textOrFile);

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string sectionName, byte[] bytes)
        where TConfig : class, new()
    {
        TConfig obj = ConfigLoader.LoadConfig<TConfig>(sectionName, bytes);
        SetSection(sectionName, obj);
    }

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(Assembly assembly, byte[] bytes)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName(assembly), bytes);

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<TConfig>(byte[] bytes)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName<TConfig>(), bytes);
    
    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string sectionName, Stream stream)
        where TConfig : class, new()
    {
        TConfig obj = ConfigLoader.LoadConfig<TConfig>(sectionName, stream);
        SetSection(sectionName, obj);
    }

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(Stream stream)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName<TConfig>(), stream);

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(Assembly assembly, Stream stream)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName(assembly), stream);

    #endregion

    #region Refresh
    /// <inheritdoc cref="_refreshsection" />
    public static void RefreshSection<TConfig>() 
        => RefreshSection(GetSectionName<TConfig>());

    /// <inheritdoc cref="_refreshsection" />
    public static void RefreshSection(Assembly assembly) 
        => RefreshSection(GetSectionName(assembly));

    /// <inheritdoc cref="_refreshsection" />
    public static void RefreshSection(string sectionName)
    {
        AssertSectionName(sectionName);

        lock (_lock)
        {
            _cache.Remove(sectionName);
        }
    }

    /// <inheritdoc cref="_refreshallsections" />
    public static void RefreshAllSections()
    {
        lock (_lock)
        {
            _cache.Clear();
        }
    }
    #endregion

    #region Helpers
    private static void AssertSectionName(string sectionName)
    {
        if (!Has(sectionName)) 
            throw new Exception($"No {nameof(sectionName)}.");
    }

    private static string GetSectionName<TConfig>()
    {
        Assembly assembly = typeof(TConfig).Assembly;
        return GetSectionName(assembly);
    }

    private static string GetSectionName(Assembly assembly)
    {
        var name = assembly.NotNull().GetName().Name;

        if (!Has(name))
            throw new Exception("Assembly has no name."); // ncrunch: no coverage

        return name.ToLower(_culture);
    }
    #endregion
}