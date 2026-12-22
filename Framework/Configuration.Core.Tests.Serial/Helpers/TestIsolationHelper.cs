namespace JJ.Framework.Configuration.Core.Tests.Serial.Helpers;

internal static class TestIsolationHelper
{
    private const int REPEATS = 3; // Subsequent loops hit cache
    private static readonly Lock _noParallel = new();

    /// <inheritdoc cref="_inisolation" />
    public static void InIsolation(Action action)
    {
        lock (_noParallel)
        {
            try
            {
                action();
            }
            finally
            {
                RefreshAllSections();
            }
        }
    }

    /// <inheritdoc cref="_isolatedwithtempfile" />
    public static void IsolatedWithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") 
        => InIsolation(() => WithTempFile(actionWithFilePath, testName));

    /// <inheritdoc cref="_loopinisolation" />
    public static void LoopInIsolation(Action action) => InIsolation(() =>
    {
        for (int i = 0; i < REPEATS; i++)
        {
            action();
        }
    });
}