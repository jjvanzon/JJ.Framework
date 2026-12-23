namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettingscore" />
public static class AppSettingsCore
{
    /// <inheritdoc cref="_get" />
    [Suppress("Trimmer", "IL2026", Justification = PropertyTypeAnd + ObjectGetType)]
    [Suppress("Trimmer", "IL3050", Justification = GenericList)]
    public static string Get(string name)
    {
        var root = CustomConfigManagerCore.GetSection<AppSettingsRootElement>("configuration");
        AppSettingElement? appSetting = root.AppSettings.NotNull().FirstOrDefault(x => x.Key.Is(name));
        if (appSetting == null) return "";
        return appSetting.Value;
    }
}