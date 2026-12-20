namespace JJ.Framework.Configuration.Core;

internal class AppSettingsRootConfig
{
    [XmlArrayItem("add")]
    public AppSettingElement[] AppSettings { get; set; } = [ ];
}