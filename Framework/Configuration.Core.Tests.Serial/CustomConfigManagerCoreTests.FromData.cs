namespace JJ.Framework.Configuration.Core.Tests.Serial;

public partial class CustomConfigManagerCoreTests
{
    // From Text
        
    [TestMethod]
    public void Test_CustomConfigManagerCore_FromText()
    {
        InIsolation(() =>
        { 
            SetSection<MyConfig>(
              $"""
              <configuration>
                <{_sectionName} noteLength="1.23" />
              </configuration>
              """);

            var config = GetSection<MyConfig>();

            AreEqual(1.23, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromText_WithSectionName()
    {
        string name = Name();

        SetSection<MyConfig>(name, 
          $"""
          <configuration>
            <{name} noteLength="2.34" />
          </configuration>
          """);

        var config = GetSection<MyConfig>(name);

        AreEqual(2.34, config.NoteLength);
    }


    [TestMethod]
    public void Test_CustomConfigManagerCore_FromText_WithAssembly()
    {
        Assembly assembly = typeof(NameHelper).Assembly;
        string name = GetSectionName(assembly);

        SetSection<MyConfig>(assembly, 
          $"""
          <configuration>
            <{name} noteLength="3.45" />
          </configuration>
          """);

        var config = GetSection<MyConfig>(assembly);

        AreEqual(3.45, config.NoteLength);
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
                <{_sectionName} noteLength="4.56" />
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
        string name = Name();

        byte[] bytes = StringToBytes(
          $"""
          <configuration>
            <{name} noteLength="5.67" />
          </configuration>
          """);

        SetSection<MyConfig>(name, bytes);

        var config = GetSection<MyConfig>(name);

        AreEqual(5.67, config.NoteLength);
    }


    [TestMethod]
    public void Test_CustomConfigManagerCore_FromBytes_WithAssembly()
    {
        Assembly assembly = typeof(Throw).Assembly;
        string name = GetSectionName(assembly);

        byte[] bytes = StringToBytes(
          $"""
          <configuration>
            <{name} noteLength="6.78" />
          </configuration>
          """);

        SetSection<MyConfig>(assembly, bytes);

        var config = GetSection<MyConfig>(assembly);

        AreEqual(6.78, config.NoteLength);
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
                <{_sectionName} noteLength="7.89" />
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
        string name = Name();

        Stream stream = StringToStream(
          $"""
          <configuration>
            <{name} noteLength="8.90" />
          </configuration>
          """);

        SetSection<MyConfig>(name, stream);

        var config = GetSection<MyConfig>(name);

        AreEqual(8.90, config.NoteLength);
    }


    [TestMethod]
    public void Test_CustomConfigManagerCore_FromStream_WithAssembly()
    {
        var assembly = typeof(Reflect).Assembly;
        var name = GetSectionName(assembly);

        Stream stream = StringToStream(
            $"""
            <configuration>
            <{name} noteLength="9.01" />
            </configuration>
            """);

        SetSection<MyConfig>(assembly, stream);

        var config = GetSection<MyConfig>(assembly);

        AreEqual(9.01, config.NoteLength);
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
                  <{_sectionName} noteLength="0.12" />
                </configuration>
                """);

            SetSection<MyConfig>(filePath);

            var config = GetSection<MyConfig>();

            AreEqual(0.12, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromFilePath_WithSectionName()
    {
        WithTempFile(filePath =>
        {
            string name = Name();

            WriteAllText(filePath,
              $"""
              <configuration>
                <{name} noteLength="9.87" />
              </configuration>
              """);

            SetSection<MyConfig>(name, filePath);

            var config = GetSection<MyConfig>(name);

            AreEqual(9.87, config.NoteLength);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_FromFilePath_WithAssembly()
    {
        WithTempFile(filePath =>
        {
            var assembly = typeof(FilledInHelper).Assembly;
            var name = GetSectionName(assembly);

            WriteAllText(
              filePath,
              $"""
              <configuration>
                <{name} noteLength="8.76" />
              </configuration>
              """);

            SetSection<MyConfig>(assembly, filePath);

            var config = GetSection<MyConfig>(assembly);

            AreEqual(8.76, config.NoteLength);
        });
    }
}
