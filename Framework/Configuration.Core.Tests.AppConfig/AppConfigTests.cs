namespace JJ.Framework.Configuration.Core.Tests.AppConfig;

[TestClass]
public class AppConfigTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_AppConfig()
    {
        AreEqual("app.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
   }
}
