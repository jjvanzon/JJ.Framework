// ReSharper disable InvocationIsCultureSensitive
namespace JJ.Framework.Configuration.Core.Tests.Serial;

[TestClass]
[DoNotParallelize]
public partial class CustomConfigManagerCoreTests
{
    private const int REPEATS = 3; // Subsequent loops hit cache
    private static readonly Assembly _assembly = typeof(MyConfig).Assembly;
    private static readonly string _sectionName = _assembly.GetAssemblyName().ToLower();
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
            var config = GetSection<MyConfig>(_sectionName);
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
            Assembly wrongAssembly = typeof(string).Assembly;
            Throws(() => GetSection<MyConfig>(wrongAssembly), "not found");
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
            var config = TryGetSection<MyConfig>(_sectionName);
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
            Assembly wrongAssembly = typeof(string).Assembly;
            var config = TryGetSection<MyConfig>(wrongAssembly);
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
}