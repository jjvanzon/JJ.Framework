namespace JJ.Framework.Configuration.Core.Tests.NCrunchConfig;

[TestClass]
public class NCrunchConfigFileLocationCoreTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_NCrunchConfigFileLocation_SettingCanBeRead()
    {
        AreEqual("nCrunch.TaskRunner.DotNetCore.20.x64.dll.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
    }
}
