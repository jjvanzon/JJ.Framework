namespace JJ.Framework.Configuration.Core.Tests.Mappers;

internal class ConfigurationRoot
{
    [XmlArray]
    [XmlArrayItem("section")]
    public IList<ConfigSectionElement> Sections { get; set; } = new List<ConfigSectionElement>();
}

internal class ConfigSectionElement
{
    
}
