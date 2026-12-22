namespace JJ.Framework.Configuration.Core.Tests.CustomPath;

[TestClass]
public class CustomConfigFileLocationCoreTests
{
    [TestMethod]
    public void Test_CustomConfigManagerCore_CustomConfigFileLocation()
    {
        const string customSubDir = "CustomConfigLocation";
        string customFilePath = Path.Combine(customSubDir, "myconfig.xml");
        const string customContent = 
          """
          <configuration>
            <myConfig audioLength="7.14" />
          </configuration>
          """;
    
        // Delete original configs
        foreach (var filePath in SupportedConfigFilePaths)
        {
            if (Exists(filePath))
                Delete(filePath); // ncrunch: no coverage
        }
    
        // Set custom location
        SupportedConfigFilePaths.Add(customFilePath);

        // Hit property setter for coverage
        SupportedConfigFilePaths = [ .. SupportedConfigFilePaths];
    
        // Write custom config location
        Directory.CreateDirectory(customSubDir);
        WriteAllText(customFilePath, customContent);
    
        // Assert current config file name
        AreEqual(customFilePath, GetConfigFilePath());
    
        // Read new value
        RefreshSection<MyConfig>();
        var config = GetSection<MyConfig>("myConfig");
        AreEqual(7.14, config.AudioLength);
    }
}
