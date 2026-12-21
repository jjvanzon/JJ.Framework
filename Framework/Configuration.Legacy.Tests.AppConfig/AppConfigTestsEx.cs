namespace JJ.Framework.Configuration.Legacy.MSBuild.Tests.Dummy;

[TestClass]
public class AppConfigTestsEx
{
    #if NET461 && !NCRUNCH

    [TestMethod]
    public void HACK_DummyTest_Net461_Excluded_FromVSTest()
    {
        Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
    }

    #else

    [TestMethod]
    public void DummyTest()
    {
        AreEqual("app.config", ConfigurationManager.AppSettings.Get("SourceConfigFile"));
    }

    #endif

}
