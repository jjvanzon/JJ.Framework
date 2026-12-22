namespace JJ.Framework.Configuration.Core.Tests;

[TestClass]
public class GetSectionTests
{
    // GetSection
    
    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection()
    {
        var config = GetSection<MyConfig>();
        AssertMyConfig(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_ByName()
    {
        var config = GetSection<MyConfig>(_sectionName);
        AssertMyConfig(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_WithAssemblyName()
    {
        var config = GetSection<MyConfig>(_assembly);
        AssertMyConfig(config);
    }
    
    // GetSection => NotFound => Exception

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_NotFound_ReturnsNull()
    {
        Throws(() => GetSection<object>(), "not found");
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_ByName_NotFound_ReturnsNull()
    {
        Throws(() => GetSection<MyConfig>("oops"), "not found");
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_GetSection_WithAssemblyName_NotFound_ReturnsNull()
    {
        Assembly wrongAssembly = typeof(string).Assembly;
        Throws(() => GetSection<MyConfig>(wrongAssembly), "not found");
    }

    // TryGetSection

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection()
    {
        var config = TryGetSection<MyConfig>();
        AssertMyConfig(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_ByName()
    {
        var config = TryGetSection<MyConfig>(_sectionName);
        AssertMyConfig(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_WithAssemblyName()
    {
        var config = TryGetSection<MyConfig>(_assembly);
        AssertMyConfig(config);
    }

    // TryGetSection => NotFound => Null
    
    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_NotFound_ReturnsNull()
    {
        var config = TryGetSection<object>();
        IsNull(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_ByName_NotFound_ReturnsNull()
    {
        var config = TryGetSection<MyConfig>("oops");
        IsNull(config);
    }

    [TestMethod]
    public void Test_CustomConfigManagerCore_TryGetSection_WithAssemblyName_NotFound_ReturnsNull()
    {
        Assembly wrongAssembly = typeof(string).Assembly;
        var config = TryGetSection<MyConfig>(wrongAssembly);
        IsNull(config);
    }
}
