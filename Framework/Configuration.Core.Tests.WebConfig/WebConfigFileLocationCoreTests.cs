namespace JJ.Framework.Configuration.Core.Tests.WebConfig;

[TestClass]
public class WebConfigFileLocationCoreTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_WebConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("web.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
   }
}
