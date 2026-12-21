namespace JJ.Framework.Configuration.Core.Tests.TestHostConfig;

[TestClass]
public class TestHostConfigFileLocationCoreTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_TestHostConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("testhost.dll.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
    }
}
