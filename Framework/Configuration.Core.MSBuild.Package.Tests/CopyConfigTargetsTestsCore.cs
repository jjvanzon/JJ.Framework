namespace JJ.Framework.Configuration.Core.MSBuild.Package.Tests;

[TestClass]
public class CopyConfigTargetsTestsCore : IDisposable
{
    private readonly CopyConfigTargetsTestBase _base = new(typeof(CopyConfigTargetsTestsCore).Namespace + ".Dummy");
    
    public void Dispose() => _base?.Dispose();

    //[TestMethod]
    //public void JJ_CopyConfig_WhenAppConfig_CopiesConfigToOutput() 
    //   => _base.JJ_CopyConfig_WhenAppConfig_CopiesConfigToOutput();

    //[TestMethod]
    //public void JJ_CopyConfig_WhenWebConfig_CopiesConfigToOutput() 
    //   => _base.JJ_CopyConfig_WhenWebConfig_CopiesConfigToOutput();

    //[TestMethod]
    //public void JJ_CopyConfig_WhenAssemblyNameConfig_CopiesConfigToOutput() 
    //   => _base.JJ_CopyConfig_WhenAssemblyNameConfig_CopiesConfigToOutput();
    
    //[TestMethod]
    //public void JJ_CopyConfig_WhenTestHostConfig_CopiesConfigToOutput() 
    //   => _base.JJ_CopyConfig_WhenTestHostConfig_CopiesConfigToOutput();

    [TestMethod]
    public void JJ_CopyConfig_WhenNoConfig_DoesNotCopyConfig() 
       => _base.JJ_CopyConfig_WhenNoConfig_DoesNotCopyConfig();

    [TestMethod]
    public void JJ_CopyConfig_WhenAppConfigAndWebConfig_AppConfigWins() 
       => _base.JJ_CopyConfig_WhenAppConfigAndWebConfig_AppConfigWins();

    [TestMethod]
    public void JJ_CopyConfig_WhenAppConfigAndTesthostConfig_AppConfigWins() 
       => _base.JJ_CopyConfig_WhenAppConfigAndTesthostConfig_AppConfigWins();
}
