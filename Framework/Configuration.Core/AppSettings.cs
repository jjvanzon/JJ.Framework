namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettings" />
public class AppSettings
{
    /// <inheritdoc cref="_appsettings" />
    internal AppSettings() { }

    /// <inheritdoc cref="_get" />
    [Suppress("Trimmer", "IL2026", Justification = PropertyTypeAnd + ObjectGetType)]
    [Suppress("Trimmer", "IL3050", Justification = GenericList)]
    public string Get(string name)
    {
        var root = CustomConfigManagerCore.GetSection<AppSettingsRootElement>("configuration");
        AppSettingElement? appSetting = root.AppSettings.NotNull().FirstOrDefault(x => x.Key.Is(name));
        if (appSetting == null) return "";
        return appSetting.Value;
    }
}