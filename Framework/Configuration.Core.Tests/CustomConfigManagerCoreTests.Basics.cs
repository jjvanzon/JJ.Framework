namespace JJ.Framework.Configuration.Core.Tests;

[TestClass]
[DoNotParallelize]
public partial class CustomConfigManagerCoreTests
{
    private const int REPEATS = 3; // Subsequent loops hit cache
    private const string SECTION_NAME = "jj.framework.configuration.core.tests";
    private static readonly Assembly _assembly = typeof(MyConfig).Assembly;
    private static readonly Lock _noParallel = new();

    // GetSection
    
    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection()
    {
        LoopInIsolation(() =>
        {
            var config = GetSection<MyConfig>();
            AssertMyConfig(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_ByName()
    {
        LoopInIsolation(() =>
        {
            var config = GetSection<MyConfig>(SECTION_NAME);
            AssertMyConfig(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_WithAssemblyName()
    {
        LoopInIsolation(() =>
        {
            
            var config = GetSection<MyConfig>(_assembly);
            AssertMyConfig(config);
        });
    }
    
    // GetSection => NotFound => Exception

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            Throws(() => GetSection<object>(), "not found");
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_ByName_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            Throws(() => GetSection<MyConfig>("oops"), "not found");
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_WithAssemblyName_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            Assembly assembly = typeof(string).Assembly;
            Throws(() => GetSection<MyConfig>(assembly), "not found");
        });
    }

    // TryGetSection

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection()
    {
        LoopInIsolation(() =>
        {
            var config = TryGetSection<MyConfig>();
            AssertMyConfig(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_ByName()
    {
        LoopInIsolation(() =>
        {
            var config = TryGetSection<MyConfig>(SECTION_NAME);
            AssertMyConfig(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_WithAssemblyName()
    {
        LoopInIsolation(() =>
        {
            var config = TryGetSection<MyConfig>(_assembly);
            AssertMyConfig(config);
        });
    }

    // TryGetSection => NotFound => Null
    
    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            var config = TryGetSection<object>();
            IsNull(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_ByName_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            var config = TryGetSection<MyConfig>("oops");
            IsNull(config);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_WithAssemblyName_NotFound_ReturnsNull()
    {
        LoopInIsolation(() =>
        {
            Assembly assembly = typeof(string).Assembly;
            var config = TryGetSection<MyConfig>(assembly);
            IsNull(config);
        });
    }

    // SetSection / RefreshSection

    [TestMethod]
    public void Test_CustomConfigManagerCore_SetSection_RefreshSection()
    {
        LoopInIsolation(() =>
        {
            // Get auto-resolved config
            var config = GetSection<MyConfig>();
            NotEqual(100, config.NoteLength);

            // Set a custom section
            SetSection(new MyConfig { NoteLength = 100 });
            config = GetSection<MyConfig>();
            AreEqual(100, config.NoteLength);

            // Clear to get auto-resolved section next loop.
            RefreshSection<MyConfig>();
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_SetSection_RefreshSection_ByName()
    {
        LoopInIsolation(() =>
        {
            // Get auto-resolved config
            var config = TryGetSection<MyConfig>("theconfig");
            IsNull(config);

            // Set a custom section
            SetSection("theconfig", new MyConfig { NoteLength = 100 });
            config = GetSection<MyConfig>("theconfig");
            AreEqual(100, config.NoteLength);

            // Clear to get auto-resolved section next loop.
            RefreshSection("theconfig");
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_SetSection_RefreshSection_WithAssemblyName()
    {
        LoopInIsolation(() =>
        {
            // Get auto-resolved config
            var config = GetSection<MyConfig>(_assembly);
            NotEqual(100, config.NoteLength);

            // Set a custom section
            SetSection(_assembly, new MyConfig { NoteLength = 100 });
            config = GetSection<MyConfig>(_assembly);
            AreEqual(100, config.NoteLength);

            // Clear to get auto-resolved section next loop.
            RefreshSection(_assembly);
        });
    }

    // Empty Cases

    [TestMethod]
    public void Test_CustomConfigManagerCore_Nullies()
    {
        Throws(() => GetSection   <MyConfig>(sectionName: ""), "no sectionName");
        Throws(() => TryGetSection<MyConfig>(sectionName: ""), "no sectionName");
        Throws(() => SetSection   <MyConfig>(xml:      null!), "no xml"        );
        Throws(() => SetSection   <MyConfig>(xml:      ""   ), "no xml"        );
        Throws(() => SetSection   <MyConfig>(xml:      " "  ), "no xml"        );
        Throws(() => SetSection   <MyConfig>(bytes:    null!), "no bytes"      );
        Throws(() => SetSection   <MyConfig>(bytes:    [ ]  ), "no bytes"      );
        Throws(() => SetSection   <MyConfig>(filePath: null!), "no filePath"   );
        Throws(() => SetSection   <MyConfig>(filePath: ""   ), "no filePath"   );
        Throws(() => SetSection   <MyConfig>(filePath: " "  ), "no filePath"   );
        Throws(() => SetSection   <MyConfig>(filePath: GetTempFilePath()), "file not found");
    }

    // Multiple Sections

    [TestMethod]
    public void Test_CustomConfigManagerCore_MultipleSections()
    {
        InIsolation(() =>
        {
            // Get the sections
            var myConfig = GetSection<MyConfig>();
            IsNotNull(myConfig);

            var configRoot = GetSection<ConfigurationRoot>("configuration");
            IsNotNull(configRoot);

            // Hit the cache
            myConfig = GetSection<MyConfig>();
            configRoot = GetSection<ConfigurationRoot>("configuration");

            // Assert MyConfig
            AssertMyConfig(myConfig);

            // Assert ConfigSections section
            const string expectedName = "jj.framework.configuration.core.tests";
            const string expectedType = "JJ.Framework.Configuration.Legacy.ConfigurationSectionHandler, JJ.Framework.Configuration.Legacy";

            IsNotNull(              configRoot);
            IsNotNull(              configRoot.ConfigSections);
            NotEqual (0,            configRoot.ConfigSections.Count); // Fails. Oops.
            IsNotNull(              configRoot.ConfigSections[0]);
            AreEqual (expectedName, configRoot.ConfigSections[0].Name);
            AreEqual (expectedType, configRoot.ConfigSections[0].Type);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_EmbeddingConfigMappingsFromOtherProject()
    {
        InIsolation(() =>
        {
            var myConfig = GetSection<MyConfig>();
            AssertMyConfig(myConfig);
            
            IsNotNull          (           myConfig.Logging);
            AreEqual           ("Console", myConfig.Logging.Type);
            NotNullOrWhiteSpace(           myConfig.Logging.Format);
            IsNotNull          (           myConfig.NCrunch.Logging);
            AreEqual           ("Console", myConfig.NCrunch.Logging.Type);
            IsNotNull          (           myConfig.NCrunch.Logging.Format);
            IsNotNull          (           myConfig.AzurePipelines.Logging);
            AreEqual           ("Trace",   myConfig.AzurePipelines.Logging.Type);
            IsNotNull          (           myConfig.AzurePipelines.Logging.Format);

            ILogger logger = LoggerFactory.CreateLogger(myConfig.Logging);
        });
    }
}
