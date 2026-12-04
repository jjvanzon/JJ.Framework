// ReSharper disable PrivateFieldCanBeConvertedToLocalVariable

// Keep these usings file-scoped (can't be used in .NonSdk project; code file excluded there.

using System.Reflection;
using JJ.Framework.Compilation.Core;
using JJ.Framework.Compilation.Core.Primitives;
using JJ.Framework.Existence.Core;
using static JJ.Framework.Testing.Core.AssertCore;
using static JJ.Framework.Common.Legacy.EmbeddedResourceHelper;

namespace JJ.Framework.Configuration.Core.MSBuild.TestBase;

/// <summary> Integration tests for JJ.Framework.Configuration.Core.MSBuild.targets. </summary>
public class CopyConfigTargetsTestBase : IDisposable
{
    private const int BuildTimeOutSec = 240;

    private readonly string _dummyCsprojFileName;
    private readonly string _assemblyConfigFileName;
    private const    string _targetsFileName        = "JJ.Framework.Configuration.Core.MSBuild.targets";
    private const    string _dummyCsFileName        = "DummyTests.cs";
    private const    string _testhostConfigFileName = "testhost.dll.config";
    private const    string _ncrunchConfigFileName  = "nCrunch.TaskRunner.DotNetCore.20.x64.dll.config";

    private const    string _tempSubDir     = "JJ.Framework.Configuration.Legacy.TestRuns";
    private const    string _tempProjSubDir = "Configuration.Legacy.Tests.Dummy";

    private readonly string _csprojContent;
    private readonly string _dummyCsFileContent;
    private readonly string _targetsFileContent;
    private readonly string _assemblyConfigContent;
    private readonly string _appConfigContent;
    private readonly string _webConfigContent;
    private readonly string _testHostConfigContent;

    private readonly DotNetOptions _options;
    private readonly string _tempSolutionDir;
    private readonly string _tempProjDir;
    private readonly string _targetsDir;
    private readonly string _targetsFilePath;
    private readonly string _csprojFilePath;
    private readonly string _dummyCsFilePath;
    private readonly string _appConfigFilePath;
    private readonly string _webConfigFilePath;
    private readonly string _sourceAssemblyConfigFilePath;
    private readonly string _sourceTestHostConfigFilePath;
    private readonly string _destAssemblyConfigFilePath;
    private readonly string _outDir;
    private readonly string _destTestHostConfigFilePath;
    private readonly string _destNCrunchConfigFilePath;

    public CopyConfigTargetsTestBase(string dummyProjectName)
    {
        if (dummyProjectName.IsNully()) throw new Exception("No " + nameof(dummyProjectName));

        _dummyCsprojFileName    = $"{dummyProjectName}.csproj";
        _assemblyConfigFileName = $"{dummyProjectName}.dll.config";

        Assembly resourceAssembly = GetCallingAssembly();

        _webConfigContent      = GetResource   (resourceAssembly, "web.config"           );
        _testHostConfigContent = GetResource   (resourceAssembly, "testhost.dll.config"  );
        _csprojContent         = GetResource   (resourceAssembly, _dummyCsprojFileName   );
        _targetsFileContent    = TryGetResource(resourceAssembly, _targetsFileName       ); // Not present in package tests, so use TryGet, not Get.
        _assemblyConfigContent = GetResource   (resourceAssembly, _assemblyConfigFileName);
        _appConfigContent      = GetResource   (resourceAssembly, "app.config"           );
        _dummyCsFileContent    = GetResource   (resourceAssembly, _dummyCsFileName       );

        _tempSolutionDir              = Path.Combine(Path.GetTempPath(), _tempSubDir, Path.GetRandomFileName().Replace(".", ""));
        _tempProjDir                  = Path.Combine(_tempSolutionDir, _tempProjSubDir);
        _targetsDir                   = Path.GetFullPath(Path.Combine(_tempProjDir, "..", "Configuration.Core.MSBuild", "build"));
        _csprojFilePath               = Path.Combine(_tempProjDir, _dummyCsprojFileName);
        _targetsFilePath              = Path.Combine(_targetsDir, _targetsFileName);
        _dummyCsFilePath              = Path.Combine(_tempProjDir, _dummyCsFileName);
        _appConfigFilePath            = Path.Combine(_tempProjDir, "app.config");
        _webConfigFilePath            = Path.Combine(_tempProjDir, "web.config");
        _sourceAssemblyConfigFilePath = Path.Combine(_tempProjDir, _assemblyConfigFileName);
        _sourceTestHostConfigFilePath = Path.Combine(_tempProjDir, _testhostConfigFileName);
        _outDir                       = Path.Combine(_tempProjDir, "bin", "Release", DotNet.RunningTargetFramework);
        _destAssemblyConfigFilePath   = Path.Combine(_outDir, _assemblyConfigFileName);
        _destTestHostConfigFilePath   = Path.Combine(_outDir, _testhostConfigFileName);
        _destNCrunchConfigFilePath    = Path.Combine(_outDir, _ncrunchConfigFileName);

        // This seemed to cause time-outs before.
        _csprojContent = PatchTargetFramework(_csprojContent);

        _options = new DotNetOptions
        {
            Dir = _tempProjDir,
            TimeOutSec = BuildTimeOutSec, 
            BuildConf = "Release",
            Verbosity = Normal,
            LogAction = Log
        };

        CreateTempDir();
        CreateTargetsDir();
        WriteCsproj();
        WriteDummyCsFile();
        WriteTargetsFile();
    }

    private void Log(string message) => Trace.WriteLine(message);

    private string TryGetResource(Assembly assembly, string fileName)
    {
        try
        {
            return GetResource(assembly, fileName);
        }
        catch // TODO: Use a new TryGetEmbeddedResourceText method instead of ignoring exception.
        { 
            return "";
        }
    }

    private string GetResource(Assembly assembly, string fileName) 
        => GetEmbeddedResourceText(assembly, "TestResources", fileName);
    
    /// <summary>
    /// Deletes the isolated temp folder and all its contents.
    /// </summary>
    internal void Cleanup()
    {
        try
        {
            if (Directory.Exists(_tempSolutionDir))
            {
                Log("Removing temp files");
                Directory.Delete(_tempSolutionDir, recursive: true);
            }
        }
        catch
        {
            // Ignore
        }
    }

    public void Dispose()
    {
        Cleanup();
        GC.SuppressFinalize(this);
    }

    ~CopyConfigTargetsTestBase() => Cleanup(); // ncrunch: no coverage

    // Tests

    public virtual void JJ_CopyConfig_WhenAppConfig_CopiesConfigToOutput()
    {
        WriteAppConfig();
        IsTrue(Exists(_appConfigFilePath));
        IsFalse(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsFalse(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    public virtual void JJ_CopyConfig_WhenWebConfig_CopiesConfigToOutput()
    {
        WriteWebConfig();
        IsFalse(Exists(_appConfigFilePath));
        IsTrue(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsFalse(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_webConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_webConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_webConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    public virtual void JJ_CopyConfig_WhenAssemblyNameConfig_CopiesConfigToOutput()
    {
        WriteAssemblyConfig();
        IsFalse(Exists(_appConfigFilePath));
        IsFalse(Exists(_webConfigFilePath));
        IsTrue(Exists(_sourceAssemblyConfigFilePath));
        IsFalse(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_assemblyConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_assemblyConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_assemblyConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    public virtual void JJ_CopyConfig_WhenTestHostConfig_CopiesConfigToOutput()
    {
        WriteTesthostConfig();
        IsFalse(Exists(_appConfigFilePath));
        IsFalse(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsTrue(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_testHostConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_testHostConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_testHostConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    public virtual void JJ_CopyConfig_WhenNoConfig_DoesNotCopyConfig()
    {
        IsFalse(Exists(_appConfigFilePath));
        IsFalse(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsFalse(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsFalse(Exists(_destTestHostConfigFilePath));
        IsFalse(Exists(_destNCrunchConfigFilePath));

        // TODO: Behavior inconsistent in NCrunch. Not sure why.
        #if !NCRUNCH
            #if NET5_0_OR_GREATER
                // .NET 5+ does not auto-create the config again, so should not exist.
                IsFalse(Exists(_destAssemblyConfigFilePath));
                // TODO: Enable once JJ.Framework.Configuration.Core.Tests.Dummy has an implementation.
                //Throws(DotNetTest); 
            #else
                // .NET 4x somehow creates a config upon build.
                // TODO: Figure out why.
                IsTrue(Exists(_destAssemblyConfigFilePath));
                // TODO: Enable once JJ.Framework.Configuration.Core.Tests.Dummy has an implementation.
                //DotNetTest(); 
            #endif
        #endif
    }

    public virtual void JJ_CopyConfig_WhenAppConfigAndWebConfig_AppConfigWins()
    {
        WriteAppConfig();
        WriteWebConfig();
        IsTrue(Exists(_appConfigFilePath));
        IsTrue(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsFalse(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    public virtual void JJ_CopyConfig_WhenAppConfigAndTesthostConfig_AppConfigWins()
    {
        WriteAppConfig();
        WriteTesthostConfig();
        IsTrue(Exists(_appConfigFilePath));
        IsFalse(Exists(_webConfigFilePath));
        IsFalse(Exists(_sourceAssemblyConfigFilePath));
        IsTrue(Exists(_sourceTestHostConfigFilePath));
        DotNetBuild();
        IsTrue(Exists(_destAssemblyConfigFilePath));
        IsTrue(Exists(_destTestHostConfigFilePath));
        IsTrue(Exists(_destNCrunchConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destAssemblyConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destTestHostConfigFilePath));
        AreEqual(_appConfigContent, ReadAllText(_destNCrunchConfigFilePath));
        DotNetTest();
    }

    // Helpers

    private void CreateTempDir()       => Directory.CreateDirectory(_tempProjDir);
    private void CreateTargetsDir()    => Directory.CreateDirectory(_targetsDir);
    private void WriteCsproj()         => WriteAllText(_csprojFilePath,               _csprojContent        );
    private void WriteDummyCsFile()    => WriteAllText(_dummyCsFilePath,              _dummyCsFileContent   );
    private void WriteAppConfig()      => WriteAllText(_appConfigFilePath,            _appConfigContent     );
    private void WriteWebConfig()      => WriteAllText(_webConfigFilePath,            _webConfigContent     );
    private void WriteAssemblyConfig() => WriteAllText(_sourceAssemblyConfigFilePath, _assemblyConfigContent);
    private void WriteTesthostConfig() => WriteAllText(_sourceTestHostConfigFilePath, _testHostConfigContent);

    private void WriteTargetsFile()
    {
        if (!string.IsNullOrWhiteSpace(_targetsFileContent)) WriteAllText(_targetsFilePath, _targetsFileContent);
    }

    /// <summary>
    /// Replacing TargetFramework(s) in the content avoids tooling issues with -p:TargetFrameworks= overrides.
    /// </summary>
    private static string PatchTargetFramework(string csprojContent)
    {
        csprojContent = Regex.Replace(csprojContent, "<TargetFrameworks>[^<]*</TargetFrameworks>", $"<TargetFrameworks>{DotNet.RunningTargetFramework}</TargetFrameworks>");
        csprojContent = Regex.Replace(csprojContent, "<TargetFramework>[^<]*</TargetFramework>",  $"<TargetFramework>{DotNet.RunningTargetFramework}</TargetFramework>");
        return csprojContent;
    }

    private void DotNetBuild()
    {
        DotNet.Restore(_options);
        DotNet.MSBuild(_options);
    }

    private void DotNetTest()
    {
        DotNet.Exe("test", _options with { Verbosity = Diagnostic });
    }
}
