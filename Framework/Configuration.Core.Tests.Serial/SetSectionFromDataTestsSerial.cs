namespace JJ.Framework.Configuration.Core.Tests.Serial;

[TestClass]
[DoNotParallelize]
public class SetSectionFromDataTestsSerial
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
}
