namespace JJ.Framework.Configuration.Core.Tests.Serial;

// HACK: 
// This alias crashes the build with a nasty error 
// "Generator 'JsonSourceGenerator' failed to generate source. [...]  Exception was of type 'InvalidOperationException' with message 'Unreachable'."
//using ConfigTuple = (string filePath, string content, bool exists);

public partial class CustomConfigManagerCoreTests
{
    // Helpers

    private const int REPEATS = 3; // Subsequent loops hit cache
    private static readonly Assembly _assembly = typeof(MyConfig).Assembly;
    private static readonly string _sectionName = _assembly.GetAssemblyName().ToLower();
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

    ///// <inheritdoc cref="_inisolation" />
    //private void IsolatedWithConfigRestore(Action action) 
    //    => IsolatedWithConfigRestore_Conservative(action);
    //
    ///// <inheritdoc cref="_inisolation" />
    //private void IsolatedWithConfigRestore_Thorough(Action action) => InIsolation(() =>
    //{
    //    var originalConfigs = GetConfigs();
    //
    //    try
    //    {
    //        action();
    //    }
    //    finally
    //    {
    //        try
    //        {
    //            DeleteConfigs();
    //            RestoreConfigs(originalConfigs);
    //        }
    //        catch { /* Ignore */ } // ncrunch: no coverage
    //    }
    //});
    //
    ///// <inheritdoc cref="_inisolation" />
    //private void IsolatedWithConfigRestore_Conservative(Action action) => InIsolation(() =>
    //{
    //    var originalConfig = GetConfig();
    //
    //    try
    //    {
    //        action();
    //    }
    //    finally
    //    {
    //        try
    //        {
    //            DeleteConfigsExcept(originalConfig);
    //            RestoreConfig(originalConfig);
    //        }
    //        catch { /* Ignore */ } // ncrunch: no coverage
    //    }
    //});

    /// <inheritdoc cref="_isolatedwithtempfile" />
    private void IsolatedWithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") 
        => InIsolation(() => WithTempFile(actionWithFilePath, testName));

    /// <inheritdoc cref="_isolatedwithtempfile" />
    private void WithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") 
    {
        string filePath = GetTempFilePath(testName);
        try
        {
            actionWithFilePath(filePath);
        }
        finally
        {
            try
            {
                if (Exists(filePath)) 
                {
                    Delete(filePath);
                }
            }
            catch { /* ignore */ } // ncrunch: no coverage
        }
    }

    //private static (string filePath, string content, bool exists) GetConfig()
    //{
    //    string filePath = GetConfigFilePath();
    //    bool exists = Exists(filePath);
    //    string content = "";
    //    if (exists)
    //    {
    //        content = ReadAllText(filePath);
    //    }
    //    return (filePath, content, exists);
    //}
    //
    //private static List<(string filePath, string content, bool exists)> GetConfigs()
    //{
    //    var configs = new List<(string filePath, string content, bool exists)>();
    //
    //    foreach (string filePath in SupportedConfigFilePaths.ToArray())
    //    {
    //        bool exists = Exists(filePath);
    //        string content = "";
    //        if (exists)
    //        {
    //            content = ReadAllText(filePath);
    //        }
    //
    //        configs.Add((filePath, content, exists));
    //    }
    //
    //    return configs;
    //}
    //
    //private static void RestoreConfigs(List<(string filePath, string content, bool exists)> originalConfigs)
    //{
    //    foreach (var originalConfig in originalConfigs)
    //    {
    //        RestoreConfig(originalConfig);
    //    }
    //}
    //
    //private static void RestoreConfig((string filePath, string content, bool exists) originalConfig)
    //{
    //    var (filePath, content, existed) = originalConfig;
    //
    //    if (existed)
    //    {
    //        WriteAllText(filePath, content);
    //    }
    //    else
    //    {
    //        if (Exists(filePath))
    //            Delete(filePath); // ncrunch: no coverage
    //    }
    //}
    //
    //private static void DeleteConfigs()
    //{
    //    foreach (string supportedFilePath in SupportedConfigFilePaths.ToArray())
    //    {
    //        if (Exists(supportedFilePath))
    //            Delete(supportedFilePath);
    //    }
    //}
    //
    //private static void DeleteConfigsExcept((string filePath, string content, bool exists) exceptConfig)
    //{
    //    string exceptFilePath = exceptConfig.exists ? exceptConfig.filePath : "";
    //    
    //    foreach (string supportedFilePath in SupportedConfigFilePaths.ToArray())
    //    {
    //        if (supportedFilePath == exceptFilePath)
    //        {
    //            continue;
    //        }
    //
    //        if (Exists(supportedFilePath))
    //            Delete(supportedFilePath);
    //    }
    //}

    /// <inheritdoc cref="_loopinisolation" />
    private void LoopInIsolation(Action action) => InIsolation(() =>
    {
        for (int i = 0; i < REPEATS; i++)
        {
            action();
        }
    });

    private static string GetTempFilePath([Caller] string testName = "")
    {
        string subFolderName = typeof(CustomConfigManagerCore).Namespace + ".TestRuns";
        string folderPath = Path.Combine(Path.GetTempPath(), subFolderName, testName);

        if (!Directory.Exists(folderPath)) 
            Directory.CreateDirectory(folderPath); // ncrunch: no coverage

        string fileName = Path.GetRandomFileName().Replace(".", "") + ".xml";

        return Path.Combine(folderPath, fileName);
    }

    private void AssertMyConfig(MyConfig? config)
    {
        IsNotNull(          config);
                            
        AreEqual (32,       config.Bits);
        AreEqual (1,        config.Channels);
        AreEqual (48000,    config.SamplingRate);
        AreEqual (Wav,      config.AudioFormat);
        AreEqual (Line,     config.Interpolation);
        AreEqual (2,        config.CourtesyFrames);
                            
        AreEqual (0.2,      config.NoteLength);
        AreEqual (1.0,      config.BarLength);
        AreEqual (0.25,     config.BeatLength);
        AreEqual (1.0,      config.AudioLength);
        AreEqual (0.25,     config.LeadingSilence);
        AreEqual (0.25,     config.TrailingSilence);
                            
        AreEqual (true,     config.AudioPlayback);
        AreEqual (false,    config.DiskCache);
        AreEqual (true,     config.MathBoost);
        AreEqual (true,     config.ParallelProcessing);
        AreEqual (false,    config.PlayAllTapes);

        AreEqual (120,      config.LeafCheckTimeOut);
        AreEqual (Continue, config.TimeOutAction);
        AreEqual (4,        config.FileExtensionMaxLength);

        IsNotNull(          config.NCrunch);
        AreEqual (false,    config.NCrunch.AudioPlayback);
        AreEqual (10,       config.NCrunch.SamplingRate);
        IsNull   (          config.NCrunch.ImpersonationMode);

        IsNotNull(          config.AzurePipelines);
        AreEqual (false,    config.AzurePipelines.AudioPlayback);
        AreEqual (300,      config.AzurePipelines.SamplingRate);
        IsNull   (          config.AzurePipelines.ImpersonationMode);
    }
}