namespace JJ.Framework.Configuration.Legacy.Tests.AppConfig;

[TestClass]
public class AppConfigFileLocationTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_Net461_Excluded_FromVSTest_Configuration_Legacy_AppConfigFileLocation()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void Test_Configuration_Legacy_AppConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("app.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif
}
