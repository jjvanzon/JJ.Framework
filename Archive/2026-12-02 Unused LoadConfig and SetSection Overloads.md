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

    
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig? TryLoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, string textOrFile) 
        where TConfig : class, new()
    {
        if (IsXmlText(textOrFile))
        {
            return TryLoadConfigFromText<TConfig>(sectionName, textOrFile);
        }
        else
        {
            return TryLoadConfigFromFile<TConfig>(sectionName, textOrFile);
        }
    }

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig? TryLoadConfigFromText<[Dyn(AllProps)]TConfig>(string sectionName, string xml) 
        where TConfig : class, new()
    {
        if (!Has(xml))
        {
            return null;
        }

        XmlDocument doc = new();
        doc.LoadXml(xml);

        TConfig? config = TryLoadConfig<TConfig>(sectionName, doc);
        if (config == null)
        {
            return null;
        }

        return config;
    }


    /*
    #region Enforce Argument Names

    #pragma warning disable IDE0051
    // ncrunch: no coverage start
    // ReSharper disable UnusedTypeParameter
    // ReSharper disable UnusedMember.Global
    // ReSharper disable UnusedMember.Local
    // ReSharper disable UnusedParameter.Global
    // ReSharper disable UnusedParameter.Local

    [Obsolete(SPECIFY_XML_OR_FILE_PATH, true)]
    private static TConfig LoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, string xmlOrFilePath) => throw new NotSupportedException(SPECIFY_XML_OR_FILE_PATH);

    [Obsolete(SPECIFY_XML_OR_FILE_PATH, true)]
    private static TConfig TryLoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, string xmlOrFilePath) => throw new NotSupportedException(SPECIFY_XML_OR_FILE_PATH);

    #endregion
    */




    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string sectionName, string filePath, NameOvl ovl1 = default, NameOvl ovl2 = default)
        where TConfig : class, new()
    {
        TConfig obj = ConfigLoader.LoadConfig<TConfig>(sectionName, filePath);
        SetSection(sectionName, obj);
    }

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(string filePath, NameOvl ovl1 = default, NameOvl ovl2 = default)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName<TConfig>(), filePath: filePath);

    /// <inheritdoc cref="_setsection" />
    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static void SetSection<[Dyn(AllProps)]TConfig>(Assembly assembly, string filePath, NameOvl ovl1 = default, NameOvl ovl2 = default)
        where TConfig : class, new()
        => SetSection<TConfig>(GetSectionName(assembly), filePath: filePath);

    
    /*
    #region Enforce Argument Names

    #pragma warning disable IDE0051
    // ncrunch: no coverage start
    // ReSharper disable UnusedTypeParameter
    // ReSharper disable UnusedMember.Global
    // ReSharper disable UnusedMember.Local
    // ReSharper disable UnusedParameter.Global

    private const string SPECIFY_XML_OR_FILE_PATH = "Specify argument name xml: or filePath: to disambiguate";

    /// <inheritdoc cref="_setsection" />
    [Obsolete(SPECIFY_XML_OR_FILE_PATH, true)]
    public static void SetSection<TConfig>(string sectionName, string xmlOrFilePath) => throw new NotSupportedException(SPECIFY_XML_OR_FILE_PATH);

    /// <inheritdoc cref="_setsection" />
    [Obsolete(SPECIFY_XML_OR_FILE_PATH, true)]
    public static void SetSection<TConfig>(Assembly assembly, string xmlOrFilePath) => throw new NotSupportedException(SPECIFY_XML_OR_FILE_PATH);

    /// <inheritdoc cref="_setsection" />
    [Obsolete(SPECIFY_XML_OR_FILE_PATH, true)]
    public static void SetSection<TConfig>(string xmlOrFilePath) => throw new NotSupportedException(SPECIFY_XML_OR_FILE_PATH);

    #endregion
    */

```

