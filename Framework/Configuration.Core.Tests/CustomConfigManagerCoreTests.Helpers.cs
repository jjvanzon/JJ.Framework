namespace JJ.Framework.Configuration.Core.Tests;

public partial class CustomConfigManagerCoreTests
{
    // Helpers

    /// <inheritdoc cref="_inisolation" />
    private void InIsolation(Action action)
    {
        lock (_noParallel)
        {
            // Remember current config
            var orgFilePath = GetConfigFileName();
            var orgContent = ReadAllText(orgFilePath);
            NotNullOrWhiteSpace(orgContent);

            try
            {
                action();
            }
            finally
            {
                // Restore original config
                try
                {
                    //foreach (string supportedFilePath in SupportedConfigFileNames.ToArray())
                    //{
                    //    if (Exists(supportedFilePath))
                    //        Delete(supportedFilePath);
                    //}

                    WriteAllText(orgFilePath, orgContent);
                }
                catch { /* Ignore */ } // ncrunch: no coverage

                RefreshAllSections();
            }
        }
    }
    
    /// <inheritdoc cref="_loopinisolation" />
    private void LoopInIsolation(Action action) => InIsolation(() =>
    {
        for (int i = 0; i < REPEATS; i++)
        {
            action();
        }
    });

    /// <inheritdoc cref="_isolatedwithtempfile" />
    private void IsolatedWithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") => InIsolation(() =>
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

    private void AssertSection(MyConfig? config)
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