#pragma warning disable IDE0002 // Redundant Static Qualifier
namespace JJ.Framework.Configuration.Core.Tests;

[TestClass]
public class AppSettingsTests
{
    [TestMethod]
    public void Test_AppSettingsCore_ClassicViaManager()
    {
        string str1 = CustomConfigManagerCore.AppSettings["mySetting"];
        AreEqual("10", str1);

        string str2 = CustomConfigManagerCore.AppSettings.Get("mySetting");
        AreEqual("10", str2);

        string str3 = CustomConfigManagerCore.AppSettings.Get("MySETting");
        AreEqual("10", str3);
    }
    [TestMethod]
    public void Test_AppSettingsCore_ShortStaticViaManager()
    {
        string str1 = AppSettings["mySetting"];
        AreEqual("10", str1);

        string str2 = AppSettings.Get("mySetting");
        AreEqual("10", str2);

        string str3 = AppSettings.Get("MySETting");
        AreEqual("10", str3);
    }

    [TestMethod]
    public void Test_AppSettingsCore_ClassicStatic()
    {
        // TODO: Add to docs suggestion to use an interface instead.
        string str1 = AppSettingsCore.Get("mySetting");
        AreEqual("10", str1);

        string str2 = AppSettingsCore.Get("MySETting");
        AreEqual("10", str2);
    }

    [TestMethod]
    public void Test_AppSettingsCore_StronglyTypedStatic()
    {
        int val = AppSettingsCore<IMySettings>.Get(x => x.MySetting);
        AreEqual(10, val);
    }

    // TODO
    [TestMethod]
    public void Test_AppSettingsCore_ViaVariable()
    {
        //int mySetting;
        //AppSettingsCore.Get(ref mySetting);
    }

    // TODO: Distinction between Get and TryGet

    // TODO: Test various variable types, nullable types.
    // TODO: Short static GetAppSetting("mySetting") or something?
    // TODO:
    // Too ugly:
    // Strongly Typed via ConfigManager?
    //int val1 = CustomConfigManagerCore.AppSettings<ISettings>[x => x.MySetting];
    //int val2 = CustomConfigManagerCore.AppSettings<ISettings>.Get(x => x.MySetting);
    //int val2 = CustomConfigManagerCore.AppSettings.Get<ISettings>(x => x.MySetting);
}
