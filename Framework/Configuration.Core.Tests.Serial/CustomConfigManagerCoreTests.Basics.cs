// ReSharper disable InvocationIsCultureSensitive
namespace JJ.Framework.Configuration.Core.Tests.Serial;

[TestClass]
[DoNotParallelize]
public partial class CustomConfigManagerCoreTests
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
}