namespace JJ.Framework.Configuration.Core.Tests.Serial;

[TestClass]
[DoNotParallelize]
public class SetSectionToObjectAndRefreshTests
{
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
        Loop(() =>
        {
            var name = Name();

            // Get auto-resolved config
            var config = TryGetSection<MyConfig>(name);
            IsNull(config);

            // Set a custom section
            SetSection(name, new MyConfig { NoteLength = 100 });
            config = GetSection<MyConfig>(name);
            AreEqual(100, config.NoteLength);

            // Clear to get auto-resolved section next loop.
            RefreshSection(name);
        });
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_SetSection_RefreshSection_WithAssemblyName()
    {
        Loop(() =>
        {
            var assembly = typeof(AssertCore).Assembly;

            // Get auto-resolved config
            var config = TryGetSection<MyConfig>(assembly);
            IsNull(config);

            // Set a custom section
            SetSection(assembly, new MyConfig { NoteLength = 100 });
            config = GetSection<MyConfig>(assembly);
            AreEqual(100, config.NoteLength);

            // Clear to get auto-resolved section next loop.
            RefreshSection(assembly);
        });
    }
}