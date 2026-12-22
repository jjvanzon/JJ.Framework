namespace JJ.Framework.Configuration.Core.Tests.Serial.Helpers;

internal class ConfigurationRoot
{
    [XmlArray()]
    [XmlArrayItem("section")]
    public IList<ConfigSectionElement> ConfigSections { get; set; } = new List<ConfigSectionElement>();
}

internal class ConfigSectionElement
{
    [XmlAttribute]
    public string Name { get; set; } = "";

    [XmlAttribute]
    public string Type { get; set; } = "";
}
