using static JJ.Framework.Configuration.Core.ConfigResolver;

#pragma warning disable IDE0060 // Unused parameter ovl1 / ovl2
// ReSharper disable MethodOverloadWithOptionalParameter
// ReSharper disable UnusedParameter.Local
// ReSharper disable UnusedParameter.Global

namespace JJ.Framework.Configuration.Core;

internal static class ConfigLoader
{
    // From Auto-Resolved

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig LoadConfig<[Dyn(AllProps)]TConfig>(string sectionName) 
        where TConfig : class, new()
    {
        string fileName = GetConfigFilePath();
        TConfig? config = TryLoadConfigFromFile<TConfig>(sectionName, filePath: fileName);
        if (config == null)
        {
            throw NewNotFoundException(sectionName);
        }
        return config;
    }

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig? TryLoadConfig<[Dyn(AllProps)]TConfig>(string sectionName) 
        where TConfig : class, new()
    {
        string? fileName = TryGetConfigFilePath();
        return TryLoadConfigFromFile<TConfig>(sectionName, filePath: fileName);
    }

    // From XML or FilePath

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig LoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, string textOrFile) 
        where TConfig : class, new()
    {
        if (IsRaw(textOrFile))
        {
            return LoadConfigFromText<TConfig>(sectionName, textOrFile);
        }
        else
        {
            return LoadConfigFromFile<TConfig>(sectionName, textOrFile);
        }
    }

    // From FilePath

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig LoadConfigFromFile<[Dyn(AllProps)]TConfig>(string sectionName, string filePath) 
        where TConfig : class, new()
    {
        if (!Has(filePath))
            throw new Exception($"No {nameof(filePath)} provided."); // ncrunch: no coverage

        if (!Exists(filePath))
            throw new Exception("File not found at: " + filePath);

        XmlDocument doc = new();
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            doc.Load(stream);
        }

        TConfig? config = TryLoadConfig<TConfig>(sectionName, doc);
        if (config == null)
        {
            throw NewNotFoundException(sectionName, $"file: {filePath}");
        }
        return config;
    }

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig? TryLoadConfigFromFile<[Dyn(AllProps)]TConfig>(string sectionName, string? filePath) 
        where TConfig : class, new()
    {
        if (!Has(filePath)) 
            return null;

        if (!Exists(filePath))
            return null; // ncrunch: no coverage

        XmlDocument doc = new();
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            doc.Load(stream);
        }
        return TryLoadConfig<TConfig>(sectionName, doc);
    }

    // From Stream

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig LoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, Stream stream)
        where TConfig : class, new()
    {
        TConfig? config = TryLoadConfig<TConfig>(sectionName, stream);
        if (config == null)
        {
            throw NewNotFoundException(sectionName, nameof(Stream));
        }
        return config;
    }

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig? TryLoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, Stream stream)
        where TConfig : class, new()
    {
        XmlDocument doc = new();
        doc.Load(stream);

        return TryLoadConfig<TConfig>(sectionName, doc);
    }

    // From Bytes

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    public static TConfig LoadConfig<[Dyn(AllProps)]TConfig>(string sectionName, byte[] bytes)
        where TConfig : class, new()
    {
        if (!Has(bytes))
        {
            throw new Exception($"No {nameof(bytes)}.");
        }

        Stream stream = BytesToStream(bytes);

        TConfig? config = TryLoadConfig<TConfig>(sectionName, stream);
        if (config == null)
        {
            throw NewNotFoundException(sectionName, nameof(bytes));
        }

        return config;
    }

    // From Text

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig LoadConfigFromText<[Dyn(AllProps)]TConfig>(string sectionName, string xml) 
        where TConfig : class, new()
    {
        if (!Has(xml))
        {
            throw new Exception($"No {nameof(xml)}.");
        }

        XmlDocument doc = new();
        doc.LoadXml(xml);

        TConfig? config = TryLoadConfig<TConfig>(sectionName, doc);
        if (config == null)
        {
            throw NewNotFoundException(sectionName, "text");
        }

        return config;
    }

    // From XmlDocument

    [TrimWarn(TrimWarning), AotWarn(AotWarning)]
    private static TConfig? TryLoadConfig<[Dyn(AllProps)] TConfig>(string sectionName, XmlDocument doc)
        where TConfig : class, new()
    {
        XmlElement docElement = doc.DocumentElement.NotNull();
        XmlElement? sectionElement = XmlHelper.TryGetElement(docElement, sectionName); // TODO: Nested sections. How does that work?

        if (sectionElement == null)
        {
            // Accept reading out the root, if the name matches.
            if (docElement.Name == sectionName) sectionElement = docElement;
        }

        if (sectionElement == null) 
        {
            // We tried...
            return null;
        }

        var converter = new XmlToObjectConverter<TConfig>();
        TConfig config = converter.Convert(sectionElement);
        return config;
    }

    // Helpers

    private static bool IsRaw(string xmlTextOrFilePath)
    {
        if (IsNullOrWhiteSpace(xmlTextOrFilePath)) 
        {
            return true;
        }
        // Span use does not seem platform safe.
        //return xmlTextOrFilePath.AsSpan().Trim()[0] == '<';
        return xmlTextOrFilePath.Trim()[0] == '<';
    }
}