// Not global; excluded in .Net48 tests
using JJ.Framework.Configuration.Core.MSBuild.TestBase;
using JJ.Framework.Configuration.Core.Tests.Dummy;
using JJ.Framework.Reflection.Core;

namespace JJ.Framework.Configuration.Core.Tests;

[TestClass]
public class CopyConfigTargetsTestsCore
{
    private readonly CopyConfigTargetsTestBase _base = new(typeof(DummyTests).GetAssemblyName());

    [TestMethod]
    public void JJ_CopyConfig_WhenAppConfig_CopiesConfigToOutput()
    {
        _base.JJ_CopyConfig_WhenAppConfig_CopiesConfigToOutput();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenWebConfig_CopiesConfigToOutput()
    {
        _base.JJ_CopyConfig_WhenWebConfig_CopiesConfigToOutput();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenAssemblyNameConfig_CopiesConfigToOutput()
    {
        _base.JJ_CopyConfig_WhenAssemblyNameConfig_CopiesConfigToOutput();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenTestHostConfig_CopiesConfigToOutput()
    {
        _base.JJ_CopyConfig_WhenTestHostConfig_CopiesConfigToOutput();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenNoConfig_DoesNotCopyConfig() 
    {
        _base.JJ_CopyConfig_WhenNoConfig_DoesNotCopyConfig();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenAppConfigAndWebConfig_AppConfigWins()
    {
        _base.JJ_CopyConfig_WhenAppConfigAndWebConfig_AppConfigWins();
    }

    [TestMethod]
    public void JJ_CopyConfig_WhenAppConfigAndTesthostConfig_AppConfigWins()
    {
        _base.JJ_CopyConfig_WhenAppConfigAndTesthostConfig_AppConfigWins();
    }
}
