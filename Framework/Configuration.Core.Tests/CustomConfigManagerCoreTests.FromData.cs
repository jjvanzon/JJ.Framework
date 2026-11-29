namespace JJ.Framework.Configuration.Core.Tests;

public partial class CustomConfigManagerCoreTests
{
    // From Text
        
    [TestMethod]
    public void Test_CustomConfigManagerCore_FromText()
    {
        InIsolation(() =>
        { 
            SetSection<MyConfig>(xml:
              $"""
              <config>
                <{SECTION_NAME} noteLength="1.23" />
              </config>
              """);

            var config = GetSection<MyConfig>();

            AreEqual(1.23, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromText_WithSectionName()
    {
        InIsolation(() =>
        { 
            SetSection<MyConfig>("theconfig", xml:
              """
              <config>
                <theconfig noteLength="2.34" />
              </config>
              """);

            var config = GetSection<MyConfig>("theconfig");

            AreEqual(2.34, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_SetSection_WithAssembly()
    {
        InIsolation(() =>
        { 
            SetSection<MyConfig>(_assembly, xml:
              $"""
              <config>
                <{SECTION_NAME} noteLength="3.45" />
              </config>
              """);

            var config = GetSection<MyConfig>(_assembly);

            AreEqual(3.45, config.NoteLength);
        });
    }

    // From Bytes
        
    [TestMethod]
    public void Test_CustomConfigManagerCore_FromBytes()
    {
        InIsolation(() =>
        {
            byte[] bytes = StringToBytes(
              $"""
              <config>
                <{SECTION_NAME} noteLength="4.56" />
              </config>
              """);

            SetSection<MyConfig>(bytes);

            var config = GetSection<MyConfig>();

            AreEqual(4.56, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromBytes_WithSectionName()
    {
        InIsolation(() =>
        {
            byte[] bytes = StringToBytes(
              """
              <config>
                <theconfig noteLength="5.67" />
              </config>
              """);

            SetSection<MyConfig>("theconfig", bytes);

            var config = GetSection<MyConfig>("theconfig");

            AreEqual(5.67, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromBytes_WithAssembly()
    {
        InIsolation(() =>
        {
            byte[] bytes = StringToBytes(
              $"""
              <config>
                <{SECTION_NAME} noteLength="6.78" />
              </config>
              """);

            SetSection<MyConfig>(_assembly, bytes);

            var config = GetSection<MyConfig>(_assembly);

            AreEqual(6.78, config.NoteLength);
        });
    }

    // From Stream
        
    [TestMethod]
    public void Test_CustomConfigManagerCore_FromStream()
    {
        InIsolation(() =>
        {
            Stream stream = StringToStream(
              $"""
              <config>
                <{SECTION_NAME} noteLength="7.89" />
              </config>
              """);

            SetSection<MyConfig>(stream);

            var config = GetSection<MyConfig>();

            AreEqual(7.89, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromStream_WithSectionName()
    {
        InIsolation(() =>
        {
            Stream stream = StringToStream(
              """
              <config>
                <theconfig noteLength="8.90" />
              </config>
              """);

            SetSection<MyConfig>("theconfig", stream);

            var config = GetSection<MyConfig>("theconfig");

            AreEqual(8.90, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromStream_WithAssembly()
    {
        InIsolation(() =>
        {
            Stream stream = StringToStream(
              $"""
              <config>
                <{SECTION_NAME} noteLength="9.01" />
              </config>
              """);

            SetSection<MyConfig>(_assembly, stream);

            var config = GetSection<MyConfig>(_assembly);

            AreEqual(9.01, config.NoteLength);
        });
    }

    // From File Path

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromFilePath()
    {
        IsolatedWithTempFile(filePath =>
        {
            WriteAllText(
                filePath,
                $"""
                <config>
                  <{SECTION_NAME} noteLength="0.12" />
                </config>
                """);

            SetSection<MyConfig>(filePath: filePath);

            var config = GetSection<MyConfig>();

            AreEqual(0.12, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromFilePath_WithSectionName()
    {
        IsolatedWithTempFile(filePath =>
        {
            WriteAllText(
                filePath,
                """
                <config>
                  <theconfig noteLength="9.87" />
                </config>
                """);

            SetSection<MyConfig>("theconfig", filePath: filePath);

            var config = GetSection<MyConfig>("theconfig");

            AreEqual(9.87, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromFilePath_WithAssembly()
    {
        IsolatedWithTempFile(filePath =>
        {
            WriteAllText(
                filePath,
                $"""
                <config>
                  <{SECTION_NAME} noteLength="8.76" />
                </config>
                """);

            SetSection<MyConfig>(_assembly, filePath: filePath);

            var config = GetSection<MyConfig>(_assembly);

            AreEqual(8.76, config.NoteLength);
        });
    }
}
