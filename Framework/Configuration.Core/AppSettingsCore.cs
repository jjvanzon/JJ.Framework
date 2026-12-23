namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettingscore" />
public static class AppSettingsCore
{
    /// <inheritdoc cref="_get" />
    [Suppress("Trimmer", "IL2026", Justification = PropertyTypeAnd + ObjectGetType)]
    [Suppress("Trimmer", "IL3050", Justification = GenericList)]
    public static string Get(string name)
    {
        // TODO: Watch out: you can only read a section name out with one type. Any attempt to deserialize to another type would fail.
        // So make the ConfigRoot more rich and expose section info too.
        var root = CustomConfigManagerCore.GetSection<AppSettingsRootElement>("configuration");
        AppSettingElement? appSetting = root.AppSettings.NotNull().FirstOrDefault(x => x.Key.Is(name));
        if (appSetting == null) return "";
        return appSetting.Value;
    }
}