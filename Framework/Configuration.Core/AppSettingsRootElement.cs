namespace JJ.Framework.Configuration.Core;

internal class AppSettingsRootElement
{
    [XmlArrayItem("add")]
    public AppSettingElement[] AppSettings { get; set; } = [ ];
}