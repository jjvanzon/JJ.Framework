namespace JJ.Framework.Configuration.Core.Tests.WebConfig;

[TestClass]
public class WebConfigTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_WebConfig()
    {
        AreEqual("web.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
   }
}
