namespace JJ.Framework.Configuration.Legacy.Tests;

using static Assert;

[TestClass]
public class CustomConfigurationManagerExTests
{
    [TestMethod]
    public void CustomConfigurationManagerEx_TryGetSection_BySectionName_ReturnsSection()
    {
        var section = 
            CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.legacy.tests") ??
            CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.legacy.package.tests") ??
            CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.nonsdk.tests");
        IsNotNull(section);
        AreEqual(100, section.IntAttribute);
        AreEqual("stringAttribute_Value", section.StringAttribute);
    }

    [TestMethod]
    public void CustomConfigurationManagerEx_TryGetSection_BySectionName_WhenAbsent_ReturnsNull()
    {
        var section = CustomConfigurationManager.TryGetSection<TestConfiguration>("nonexistent.section");
        IsNull(section);
    }
}
