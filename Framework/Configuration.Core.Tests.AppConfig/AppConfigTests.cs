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
    public void Test_CustomConfigManagerCore_ConfigFileLocation_AppConfig()
    {
        var config = CustomConfigManagerCore.GetSection<ConfigRoot>("configuration");
        NotNull            (              config);
        NotNull            (              config.AppSettings);
        AreEqual           (1,            config.AppSettings.Length);
        NotNullOrWhiteSpace(              config.AppSettings[0].Value);
        AreEqual           ("app.config", config.AppSettings[0].Value);
   }
}
