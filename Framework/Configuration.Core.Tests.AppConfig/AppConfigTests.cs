using JJ.Framework.Existence.Core;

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

    private static class AppSettings
    {
        public static string Get(string name)
        {
            var config = CustomConfigManagerCore.GetSection<ConfigRoot>("configuration");
            AppSetting? setting = config.AppSettings.FirstOrDefault(appSetting => appSetting.Key.Is(name));
            if (setting == null) return "";
            return setting.Value;
        }
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_AppConfig()
    {
        AreEqual("app.config", AppSettings.Get("SourceFileName"));
   }
}
