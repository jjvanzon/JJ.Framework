namespace JJ.Framework.Configuration.Core;

internal class AppSettingElement
{
    [XmlAttribute] 
    public string Key { get; set; } = "";

    [XmlAttribute] 
    public string Value { get; set; } = "";
}