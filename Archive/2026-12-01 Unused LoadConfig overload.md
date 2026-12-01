```cs
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig LoadConfig<[Dyn(AllProps)] TConfig>(string sectionName, XmlDocument doc)
        where TConfig : class, new()
    {
        var config = TryLoadConfig<TConfig>(sectionName, doc);
        if (config == null)
        {
            throw NewNotFoundException(sectionName);
        }
        return config;
    }
```