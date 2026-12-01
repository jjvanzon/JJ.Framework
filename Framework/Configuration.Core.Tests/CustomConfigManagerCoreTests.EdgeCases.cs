// ReSharper disable UseSymbolAlias
namespace JJ.Framework.Configuration.Core.Tests;

public partial class CustomConfigManagerCoreTests
{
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

    // Section Not Found

    [TestMethod]
    public void Test_CustomConfigManagerCore_SectionNotFound()
    {
        IsolatedWithTempFile(tempFilePath =>
        {
            // Data
            const string xml = "<root><my.section/></root>";
            byte[] bytes = StringToBytes(xml);
            Stream stream = BytesToStream(bytes);
            WriteAllText(tempFilePath, xml);

            // Correct Cases
            SetSection<object>("my.section", xml: xml              );
            SetSection<object>("my.section", bytes                 );
            SetSection<object>("my.section", stream                );
            SetSection<object>("my.section", filePath: tempFilePath);

            stream.Position = 0;

            // Failure Messages
            Throws(() => SetSection<object>("the.section", xml: xml              ), "Config section 'the.section' not found in text");
            Throws(() => SetSection<object>("the.section", bytes                 ), "Config section 'the.section' not found in bytes");
            Throws(() => SetSection<object>("the.section", stream                ), "Config section 'the.section' not found in Stream");
            Throws(() => SetSection<object>("the.section", filePath: tempFilePath), "Config section 'the.section' not found in file", tempFilePath);
            Throws(() => GetSection<object>("the.section"                        ), "Config section 'the.section' not found in any of the files", "in folder");
        });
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