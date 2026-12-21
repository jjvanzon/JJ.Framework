namespace JJ.Framework.Configuration.Legacy.Tests.NCrunchConfig;

[TestClass]
public class NCrunchConfigFileLocationTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_Net461_Excluded_FromVSTest_Configuration_Legacy_NCrunchConfigFileLocation()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void Test_Configuration_Legacy_NCrunchConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("nCrunch.TaskRunner.DotNetCore.20.x64.dll.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif
}
