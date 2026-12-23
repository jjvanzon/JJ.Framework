namespace JJ.Framework.Configuration.Core.Tests;

[TestClass]
public class ConfigEdgeCaseTests
{
    // Empty Cases

    [TestMethod]
    public void Test_CustomConfigManagerCore_Nullies()
    {
        string? @null = null;
        Throws(() => GetSection   <MyConfig>(sectionName: ""  ), "no sectionName");
        Throws(() => TryGetSection<MyConfig>(sectionName: ""  ), "no sectionName");
        Throws(() => SetSection   <MyConfig>(textOrFile: null!), "no xml"        );
        Throws(() => SetSection   <MyConfig>(""               ), "no xml"        );
        Throws(() => SetSection   <MyConfig>(" "              ), "no xml"        );
        Throws(() => SetSection   <MyConfig>(bytes: null!     ), "no bytes"      );
        Throws(() => SetSection   <MyConfig>(bytes: [ ]       ), "no bytes"      );
        Throws(() => SetSection   <MyConfig>(GetTempFilePath()), "file not found");
    }

    // Section Not Found

    [TestMethod]
    public void Test_CustomConfigManagerCore_SectionNotFound()
    {
        WithTempFile(tempFilePath =>
        {
            // Data
            const string xml = "<root><my.section/></root>";
            byte[] bytes = StringToBytes(xml);
            Stream stream = BytesToStream(bytes);
            WriteAllText(tempFilePath, xml);

            // Correct Cases
            SetSection<object>("my.section", xml         );
            SetSection<object>("my.section", bytes       );
            SetSection<object>("my.section", stream      );
            SetSection<object>("my.section", tempFilePath);

            stream.Position = 0;

            // Failure Messages
            Throws(() => SetSection<object>("the.section", xml         ), "Config section 'the.section' not found in text");
            Throws(() => SetSection<object>("the.section", bytes       ), "Config section 'the.section' not found in bytes");
            Throws(() => SetSection<object>("the.section", stream      ), "Config section 'the.section' not found in Stream");
            Throws(() => SetSection<object>("the.section", tempFilePath), "Config section 'the.section' not found in file", tempFilePath);
            Throws(() => GetSection<object>("the.section"              ), "Config section 'the.section' not found in any of the files", "in folder", "(exists)");
        });
    }
        // Multiple Sections

    [TestMethod]
    public void Test_CustomConfigManagerCore_MultipleSections()
    {
        // Get the sections
        var myConfig = GetSection<MyConfig>();
        IsNotNull(myConfig);

        var myOtherConfig = GetSection<MyOtherConfig>("myOtherConfig");
        IsNotNull(myOtherConfig);

        // Hit the cache
        myConfig = GetSection<MyConfig>();
        myOtherConfig = GetSection<MyOtherConfig>("myOtherConfig");

        // Assert MyConfig
        AssertMyConfig(myConfig);

        // Assert Config2
        AreEqual(20, myOtherConfig.Value);

        // Assert
        // TODO: Simulate reading out the section "configuration" with the wrong type. It should raise an exception saying what to do: use the framework's own mapping type. For behavior compatible with System.Configuration. (Can we make it better intead?)
        // TODO: Use for assertion of a later config root reading.
        //// Assert ConfigSections section
        //const string expectedType = "JJ.Framework.Configuration.Legacy.ConfigurationSectionHandler, JJ.Framework.Configuration.Legacy";
        //
        //IsNotNull(              configRoot);
        //IsNotNull(              configRoot.ConfigSections);
        //NotEqual (0,            configRoot.ConfigSections.Count); // Fails. Oops.
        //IsNotNull(              configRoot.ConfigSections[0]);
        //AreEqual (_sectionName, configRoot.ConfigSections[0].Name);
        //AreEqual (expectedType, configRoot.ConfigSections[0].Type);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_EmbeddingConfigMappingsFromOtherProject()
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
        IsNotNull(logger);
    }
}
