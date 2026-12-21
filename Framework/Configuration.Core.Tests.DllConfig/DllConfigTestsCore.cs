namespace JJ.Framework.Configuration.Core.Tests.DllConfig;

[TestClass]
public class DllConfigTestsCore
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocation_DllConfig()
    {
        AreEqual(".dll.config", CustomConfigManagerCore.AppSettings.Get("SourceConfigFile"));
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
