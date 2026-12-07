#if NET461
namespace JJ.Framework.Configuration.Legacy.Tests;

/// <summary>
/// .NET 461 test runs for SDK-style projects fail to read config file
/// from the right folder and nothing but this hack might make it work.
/// </summary>
[TestClass]
public class Net461Support
{
    [AssemblyInitialize]
    public static void AssemblyInit(TestContext _)
    {
        AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Assembly.GetExecutingAssembly().Location + ".config");
        typeof(ConfigurationManager).GetField("s_initState", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, 0);
        typeof(ConfigurationManager).GetField("s_configSystem", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, null);
        typeof(ConfigurationManager).Assembly.GetType("System.Configuration.ClientConfigPaths")
                ?.GetField("s_current", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, null);
    }
}
#endif