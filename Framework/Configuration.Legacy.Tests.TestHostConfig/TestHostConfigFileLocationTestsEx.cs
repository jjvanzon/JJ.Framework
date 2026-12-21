namespace JJ.Framework.Configuration.Legacy.Tests.TestHostConfig;

[TestClass]
public class TestHostConfigFileLocationTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_Net461_Excluded_FromVSTest_Configuration_Legacy_TestHostConfigFileLocation()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void Test_Configuration_Legacy_TestHostConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("testhost.dll.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif
}
