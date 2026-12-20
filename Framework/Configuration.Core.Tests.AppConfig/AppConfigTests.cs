namespace JJ.Framework.Configuration.Core.Tests.AppConfig;

[TestClass]
public class AppConfigTests
{
    // HACK: Read AppSettings by tapping into (flexible) GetSection behavior.
    // TODO: Use built-in support for AppSettings from Configuration.Core once it's finished.
        
    private class ConfigRoot
    {
        [XmlArrayItem("add")]
        public AppSetting[] AppSettings { get; set; } = [ ];
    }

    private class AppSetting
    {
        [XmlAttribute] public string Key { get; set; } = "";
        [XmlAttribute] public string Value { get; set; } = "";
    }

    [TestMethod]
    public void DummyTest()
    {
        ConfigRoot config = CustomConfigManagerCore.GetSection<ConfigRoot>("configuration");
        Assert.IsNotNull(config);
        Assert.IsNotNull(config.AppSettings);
        Assert.AreEqual(1, config.AppSettings.Length);
        string value = config.AppSettings[0].Value;
        Assert.IsFalse(string.IsNullOrWhiteSpace(value));
        Assert.AreEqual("app.config", value);
   }
}
