namespace JJ.Framework.Configuration.Core.Tests.DllConfig;

[TestClass]
public class WebConfigTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_DllConfig()
    {
        AreEqual("JJ.Framework.Configuration.Core.Tests.DllConfig.dll.config", CustomConfigManagerCore.AppSettings.Get("SourceFileName"));
    }

    #if !NETFRAMEWORK

    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_DllConfig_NameMatchesEntryAssemblyName()
    {
        string expectedFileName = GetExpectedConfigFileName();
        AreEqual(expectedFileName, CustomConfigManagerCore.GetConfigFilePath());
    }

    private string GetExpectedConfigFileName()
    {
        string? entryAssemblyName = GetEntryAssembly().NotNull().GetName().NotNull().Name;
        NotNullOrWhiteSpace(entryAssemblyName);
        string fileName = entryAssemblyName + ".dll.config";
        return fileName;
    }

    #endif
}
