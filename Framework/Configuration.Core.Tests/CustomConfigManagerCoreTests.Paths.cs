namespace JJ.Framework.Configuration.Core.Tests;

public partial class CustomConfigManagerCoreTests
{
    // Config File Locations

    [TestMethod]
    public void Test_CustomConfigManagerCore_ConfigFileLocations()
    {
        InIsolation(() =>
        {
            // Remember current config
            var orgFilePath = TryGetConfigFileName();
            NotNullOrWhiteSpace(orgFilePath);
            IsTrue(File.Exists(orgFilePath));
            var orgContent = ReadAllText(orgFilePath);
            NotNullOrWhiteSpace(orgContent);

            try
            {
                // No config file
                {
                    Delete(orgFilePath);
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
                      <config>
                        <{SECTION_NAME} audioLength="3.14" />
                      </config>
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
                      <config>
                        <{SECTION_NAME} audioLength="4.14" />
                      </config>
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
                      <config>
                        <{SECTION_NAME} audioLength="5.14" />
                      </config>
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
                      <config>
                        <{SECTION_NAME} audioLength="6.14" />
                      </config>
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

                // {YourProjectName}.dll.config
                {
                    // Create File
                    Assembly? entryAssembly = GetEntryAssembly();
                    if (entryAssembly == null)
                    {
                        // EntryAssembly is sometimes null in Test Explorer, Debugger and NCrunch.
                        return;
                    }
                    string? entryAssemblyName = entryAssembly.GetName().NotNull().Name;
                    NotNullOrWhiteSpace(entryAssemblyName);
                    string fileName = entryAssemblyName + ".dll.config";
                    const string content = $"""
                      <config>
                        <{SECTION_NAME} audioLength="6.14" />
                      </config>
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
            }
            finally
            {
                // Restore original config
                try
                {
                    WriteAllText(orgFilePath, orgContent);
                }
                catch { /* Ignore */ } // ncrunch: no coverage
            }
        });
    }

    //[TestMethod]
    //public void Test_CustomConfigManagerCore_CustomConfigFileLocation()
    //{
    //    InIsolation(() =>
    //    {
    //        try
    //        {
    //            const string customConfigSubDir = "CustomConfigLocation";
    //            string customConfigFilePath = Combine(customConfigSubDir, "myconfig.xml");
    //
    //            // Delete original config
    //            var originalConfigFileName = GetConfigFileName();
    //            //AreEqual("app.config", originalConfigFileName); // Throrough check, though circumstantial.
    //            Delete(originalConfigFileName);
    //
    //            // Write custom config location
    //            Directory.CreateDirectory(customConfigSubDir);
    //
    //            const string content = $"""
    //                <config>
    //                <{SECTION_NAME} audioLength="7.14" />
    //                </config>
    //                """;
    //
    //            WriteAllText(customConfigFilePath, content);
    //
    //            // Set custom config location
    //            SupportedConfigFileNames.Add(customConfigFilePath);
    //
    //            // Get current config file name
    //            AreEqual(customConfigFilePath, GetConfigFileName());
    //
    //            // Read new value
    //            RefreshSection<MyConfig>();
    //            var config = GetSection<MyConfig>();
    //            AreEqual(7.14, config.AudioLength);
    //        }
    //        finally
    //        {
    //            // TODO: Restore state
    //        }
    //    });
    //}
}
