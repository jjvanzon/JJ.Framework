using JJ.Framework.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using JJ.Framework.Xml;
using System.Configuration;

namespace JJ.Framework.Configuration.Legacy
{
    public static partial class CustomConfigurationManager
    {
        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T GetSection<[Dyn(AllProperties)] T>()
            where T : new()
        {
            Assembly assembly = typeof(T).Assembly;
            return GetSection<T>(assembly);
        }

        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T GetSection<[Dyn(AllProperties)] T>(Assembly assembly)
            where T : new()
        {
            string sectionName = assembly.GetName().Name.ToLower();
            return GetSection<T>(sectionName);
        }

        // TODO: Caching by section name makes you unable to use different mapping classes for the same section.

        private static object _sectionDictionaryLock = new object();
        private static Dictionary<string, object> _sectionDictionary = new Dictionary<string, object>();

        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T GetSection<[Dyn(AllProperties)] T>(string sectionName)
            where T : new()
        {
            lock (_sectionDictionaryLock)
            {
                object section;
                if (!_sectionDictionary.TryGetValue(sectionName, out section))
                {
                    XmlElement sourceXmlElement = (XmlElement)ConfigurationManager.GetSection(sectionName);
                    if (sourceXmlElement == null)
                    {
                        #if NET461
                            string configurationFile = AppDomain.CurrentDomain?.SetupInformation?.ConfigurationFile;
                            throw new Exception(String.Format(
                                "Configuration section '{0}' not found. " + 
                                "AppDomain.CurrentDomain?.SetupInformation?.ConfigurationFile = {1}", 
                                sectionName, configurationFile));
                        #else
                            throw new Exception(String.Format("Configuration section '{0}' not found.", sectionName));
                        #endif
                    }

                    var converter = new XmlToObjectConverter<T>();
                    section = converter.Convert(sourceXmlElement);

                    _sectionDictionary[sectionName] = section;
                }

                return (T)section;
            }
        }

        public static void RefreshSection(string sectionName)
        {
            lock (_sectionDictionary)
            {
                if (_sectionDictionary.ContainsKey(sectionName))
                {
                    _sectionDictionary.Remove(sectionName);
                }
            }

            ConfigurationManager.RefreshSection(sectionName);
        }
    }
}
