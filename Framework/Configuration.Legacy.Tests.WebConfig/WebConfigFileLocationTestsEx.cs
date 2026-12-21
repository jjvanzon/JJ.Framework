namespace JJ.Framework.Configuration.Legacy.Tests.WebConfig;

[TestClass]
public class WebConfigFileLocationTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_Net461_Excluded_FromVSTest_Configuration_Legacy_WebConfigFileLocation()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void Test_Configuration_Legacy_WebConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("web.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif
}
