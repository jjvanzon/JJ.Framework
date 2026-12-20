using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace JJ.Framework.Configuration.Legacy.MSBuild.Package.Tests.Dummy;

[TestClass]
public class DummyTests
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
        string? name = System.Configuration.ConfigurationManager.AppSettings.Get("SourceConfigFile");
        Assert.IsNotNull(name);
    }

    #endif
}
