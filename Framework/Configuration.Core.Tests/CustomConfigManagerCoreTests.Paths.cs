// ReSharper disable RedundantJumpStatement
namespace JJ.Framework.Configuration.Core.Tests;

public partial class CustomConfigManagerCoreTests
{
    // Config File Locations

    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocations()
    {
        IsolatedWithConfigRestore(() =>
        {
            // No config file
            {
                Delete(GetConfigFileName());
                Delete("app.config");
                Delete("web.config");
                Delete("testhost.dll.config");
                Delete("nCrunch.TaskRunner.DotNetCore.20.x64.dll.config");
                RefreshSection<MyConfig>();
                var config = TryGetSection<MyConfig>();
                IsNull(config);
                Throws(() => GetSection<MyConfig>(), "no config file found");
            }

            // app.config
            {
                // Create File
                const string fileName = "app.config";
                const string content = $"""
                  <configuration>
                    <{SECTION_NAME} audioLength="3.14" />
                  </configuration>
                  """;
                WriteAllText(fileName, content);
                AreEqual(fileName, GetConfigFileName());

                // Assert
                var config = GetSection<MyConfig>();
                NotNull(config);
                AreEqual(3.14, config.AudioLength);

                // Delete file
                Delete(fileName);
                IsNullOrWhiteSpace(TryGetConfigFileName());
            }

            // web.config
            {
                // Create File
                const string fileName = "web.config";
                const string content = $"""
                  <configuration>
                    <{SECTION_NAME} audioLength="4.14" />
                  </configuration>
                  """;
                WriteAllText(fileName, content);
                AreEqual(fileName, GetConfigFileName());

                // State cached
                var config = GetSection<MyConfig>();
                AreEqual(3.14, config.AudioLength);

                // Until RefreshSection
                RefreshSection<MyConfig>();
                config = GetSection<MyConfig>();
                NotNull(config);
                AreEqual(4.14, config.AudioLength);

                // Delete File
                Delete(fileName);
                IsNullOrWhiteSpace(TryGetConfigFileName());
            }

            // testhost.dll.config
            {
                // Create File
                const string fileName = "testhost.dll.config";
                const string content = $"""
                  <configuration>
                    <{SECTION_NAME} audioLength="5.14" />
                  </configuration>
                  """;
                WriteAllText(fileName, content);
                AreEqual(fileName, GetConfigFileName());

                // Assert
                RefreshSection<MyConfig>();
                var config = GetSection<MyConfig>();
                NotNull(config);
                AreEqual(5.14, config.AudioLength);

                // Delete File
                Delete(fileName);
                IsNullOrWhiteSpace(TryGetConfigFileName());
            }

            // nCrunch.TaskRunner.DotNetCore.20.x64.dll.config
            {
                // Create File
                const string fileName = "nCrunch.TaskRunner.DotNetCore.20.x64.dll.config";
                const string content = $"""
                  <configuration>
                    <{SECTION_NAME} audioLength="6.14" />
                  </configuration>
                  """;
                WriteAllText(fileName, content);
                AreEqual(fileName, GetConfigFileName());

                // Assert
                RefreshSection<MyConfig>();
                var config = GetSection<MyConfig>();
                NotNull(config);
                AreEqual(6.14, config.AudioLength);

                // Delete File
                Delete(fileName);
                IsNullOrWhiteSpace(TryGetConfigFileName());
            }

            #if !NETFRAMEWORK
            // {YourProjectName}.dll.config
            {

                // Create File
                Assembly? entryAssembly = GetEntryAssembly();
                if (entryAssembly == null) return; // EntryAssembly is not always filled in.
                string? entryAssemblyName = entryAssembly.GetName().NotNull().Name;
                NotNullOrWhiteSpace(entryAssemblyName);
                string fileName = entryAssemblyName + ".dll.config";
                const string content = $"""
                  <configuration>
                    <{SECTION_NAME} audioLength="6.14" />
                  </configuration>
                  """;
                WriteAllText(fileName, content);
                AreEqual(fileName, GetConfigFileName());

                // Assert
                RefreshSection<MyConfig>();
                var config = GetSection<MyConfig>();
                NotNull(config);
                AreEqual(6.14, config.AudioLength);

                // Delete File
                Delete(fileName);
                IsNullOrWhiteSpace(TryGetConfigFileName());
            }
            #endif
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_CustomConfigFileLocation()
    {
        IsolatedWithConfigRestore(() =>
        {
            const string customSubDir = "CustomConfigLocation";
            string customFilePath = Path.Combine(customSubDir, "myconfig.xml");
            const string customContent = $"""
              <configuration>
                <{SECTION_NAME} audioLength="7.14" />
              </configuration>
              """;
    
            // Delete original configs
            foreach (var filePath in SupportedConfigFileNames)
            {
                if (Exists(filePath))
                    Delete(filePath);
            }
    
            // Set custom location
            SupportedConfigFileNames.Add(customFilePath);

            // Hit property setter for coverage
            SupportedConfigFileNames = [ .. SupportedConfigFileNames];
    
            // Write custom config location
            Directory.CreateDirectory(customSubDir);
            WriteAllText(customFilePath, customContent);
    
            // Assert current config file name
            AreEqual(customFilePath, GetConfigFileName());
    
            // Read new value
            RefreshSection<MyConfig>();
            var config = GetSection<MyConfig>();
            AreEqual(7.14, config.AudioLength);
        });
    }
}
