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

    // Impossible syntaxes:
    
    // int val = CustomConfigManagerCore.AppSettings.Get<ISettings>(x => x.MySetting);
    //   (2nd type argumetn needs to be passed for the value type.)

    // int val = CustomConfigManagerCore.AppSettings<ISettings>[x => x.MySetting]; 
    //   (Indexer can't be generic.)

    // int val = CustomConfigManagerCore.AppSettings<ISettings>.Get(x => x.MySetting);
    //   (Property can't be generic.)

    // int val = CustomConfigManagerCore.AppSettings<ISettings>().Get(x => x.MySetting);
    //   (AppSettings<T> method would clash with the property.)
}
