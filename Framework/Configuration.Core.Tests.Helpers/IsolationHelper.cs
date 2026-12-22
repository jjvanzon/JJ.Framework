namespace JJ.Framework.Configuration.Core.Tests.Helpers;

public static class IsolationHelper
{
    private static readonly Lock _noParallel = new();

    /// <inheritdoc cref="_inisolation" />
    public static void InIsolation(Action action)
    {
        ThrowIfNull(action);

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
    public static void LoopInIsolation(Action action) 
        => InIsolation(() => Loop(action));
}