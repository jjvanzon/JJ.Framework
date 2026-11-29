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
              <configuration>
                <{SECTION_NAME} noteLength="1.23" />
              </configuration>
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
              <configuration>
                <theconfig noteLength="2.34" />
              </configuration>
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
              <configuration>
                <{SECTION_NAME} noteLength="3.45" />
              </configuration>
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
              <configuration>
                <{SECTION_NAME} noteLength="4.56" />
              </configuration>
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
              <configuration>
                <theconfig noteLength="5.67" />
              </configuration>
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
              <configuration>
                <{SECTION_NAME} noteLength="6.78" />
              </configuration>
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
              <configuration>
                <{SECTION_NAME} noteLength="7.89" />
              </configuration>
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
              <configuration>
                <theconfig noteLength="8.90" />
              </configuration>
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
              <configuration>
                <{SECTION_NAME} noteLength="9.01" />
              </configuration>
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
                <configuration>
                  <{SECTION_NAME} noteLength="0.12" />
                </configuration>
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
                <configuration>
                  <theconfig noteLength="9.87" />
                </configuration>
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
                <configuration>
                  <{SECTION_NAME} noteLength="8.76" />
                </configuration>
                """);

            SetSection<MyConfig>(_assembly, filePath: filePath);

            var config = GetSection<MyConfig>(_assembly);

            AreEqual(8.76, config.NoteLength);
        });
    }
}
