namespace JJ.Framework.Configuration.Core.Tests.WebConfig;

[TestClass]
public class WebConfigTestsCore
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_WebConfig()
    {
        AreEqual("web.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
   }
}
