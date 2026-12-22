namespace JJ.Framework.Configuration.Core.Tests.Serial;

public partial class CustomConfigManagerCoreTests
{
    // Helpers

    private const int REPEATS = 3; // Subsequent loops hit cache
    private static readonly Lock _noParallel = new();

    /// <inheritdoc cref="_inisolation" />
    private void InIsolation(Action action)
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
    private void IsolatedWithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") 
        => InIsolation(() => WithTempFile(actionWithFilePath, testName));

    /// <inheritdoc cref="_loopinisolation" />
    private void LoopInIsolation(Action action) => InIsolation(() =>
    {
        for (int i = 0; i < REPEATS; i++)
        {
            action();
        }
    });
}