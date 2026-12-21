namespace JJ.Framework.Configuration.Legacy.Tests.WebConfig;

[TestClass]
public class WebConfigTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_Net461_Excluded_FromVSTest_Configuration_Legacy_ConfigFileLocation_WebConfig()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void Test_Configuration_Legacy_ConfigFileLocation_WebConfig()
    {
        AreEqual("web.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif

}
