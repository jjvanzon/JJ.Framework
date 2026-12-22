// ReSharper disable InvocationIsCultureSensitive
namespace JJ.Framework.Configuration.Core.Tests.Helpers;

public static class TestHelper
{
    private const int REPEATS = 3; // Subsequent loops hit cache
    public static readonly Assembly _assembly = typeof(MyConfig).Assembly;
    public static readonly string _sectionName = _assembly.GetAssemblyName().ToLower();

    public static void AssertMyConfig(MyConfig? config)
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

    public static void Loop(Action action)
    {
        ThrowIfNull(action);

        for (int i = 0; i < REPEATS; i++)
        {
            action();
        }
    }

    public static void WithTempFile(Action<string> actionWithFilePath, [Caller] string testName = "") 
    {
        ThrowIfNull(actionWithFilePath);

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

    public static string GetTempFilePath([Caller] string testName = "")
    {
        string subFolderName = typeof(CustomConfigManagerCore).Namespace + ".TestRuns";
        string folderPath = Path.Combine(Path.GetTempPath(), subFolderName, testName);

        if (!Directory.Exists(folderPath)) 
            Directory.CreateDirectory(folderPath); // ncrunch: no coverage

        string fileName = Path.GetRandomFileName().Replace(".", "") + ".xml";

        return Path.Combine(folderPath, fileName);
    }
}