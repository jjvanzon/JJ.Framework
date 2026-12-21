```cs
        var section2 = CustomConfigManagerCore.GetSection<Add>("add");
        // TODO: Implement when AppSettings<T> is supported in JJ.Framework.Configuration.Core.
        //string? name = System.Configuration.ConfigurationManager.AppSettings.Get("SourceFileName");
        //Assert.IsNotNull(name);
        // TODO: Add code specific for Configuration.Core once it supports AppSettings

        var config = CustomConfigManagerCore.GetSection<ConfigRoot>("configuration");
        NotNull            (              config);
        NotNull            (              config.AppSettings);
        AreEqual           (1,            config.AppSettings.Length);
        NotNullOrWhiteSpace(              config.AppSettings[0].Value);
        AreEqual           ("app.config", config.AppSettings[0].Value);

        NotNullOrWhiteSpace(sourceFileName);

    // HACK: Read AppSettings by tapping into (flexible) GetSection behavior.
    // TODO: Use built-in support for AppSettings from Configuration.Core once it's finished.



    [TestMethod]
    public void Test_CustomConfigManagerCore_AppConfigFileLocation_HasExpectedName()
    {
        AreEqual("app.config", CustomConfigManagerCore.GetConfigFilePath());
    }
```