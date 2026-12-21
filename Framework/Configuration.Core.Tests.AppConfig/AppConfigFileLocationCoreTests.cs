namespace JJ.Framework.Configuration.Core.Tests.AppConfig;

[TestClass]
public class AppConfigFileLocationCoreTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_AppConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("app.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
   }
}
