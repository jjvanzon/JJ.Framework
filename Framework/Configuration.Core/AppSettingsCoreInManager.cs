namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettingscoreinmanager" />
public class AppSettingsCoreInManager
{
    /// <inheritdoc cref="_appsettingscoreinmanager" />
    internal AppSettingsCoreInManager() { }

    /// <inheritdoc cref="_get" />
    [Suppress("Trimmer", "IL2026", Justification = PropertyTypeAnd + ObjectGetType)]
    [Suppress("Trimmer", "IL3050", Justification = GenericList)]
    public string Get(string name) => AppSettingsCore.Get(name);

    /// <inheritdoc cref="_indexer" />
    public string this[string name] => AppSettingsCore.Get(name);
}