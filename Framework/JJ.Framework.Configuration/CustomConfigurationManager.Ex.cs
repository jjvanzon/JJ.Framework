using System;
using System.Reflection;
//using static JJ.Framework.Reflection.Core.Reflect;
#pragma warning disable CS0168 // Variable is declared but never used

namespace JJ.Framework.Configuration.Legacy
{
    public static partial class CustomConfigurationManager
    {
        /// <inheritdoc cref="_trygetsection"/>
        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T? TryGetSection<[Dyn(AllProperties)] T>(Assembly assembly)
            where T: new()
        {
            T? config = default;
            
            try
            {
                config = CustomConfigurationManager.GetSection<T>(assembly);
            }
            catch (Exception ex)
            {
                AssertExceptionIsAllowed(ex);
            }
            
            return config;
        }
        
        /// <inheritdoc cref="_trygetsection"/>
        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T? TryGetSection<[Dyn(AllProperties)] T>(string sectionName)
            where T: new()
        {
            T? config = default;
            
            try
            {
                config = CustomConfigurationManager.GetSection<T>(sectionName);
            }
            catch (Exception ex)
            {
                AssertExceptionIsAllowed(ex);
            }
            
            return config;
        }
        
        /// <inheritdoc cref="_trygetsection"/>
        [TrimWarn(PropertyTypeAnd + ObjectGetType)]
        [AotWarn(GenericList)]
        public static T? TryGetSection<[Dyn(AllProperties)] T>()
            where T: class, new()
        {
            T? config = null;
            
            try
            {
                config = CustomConfigurationManager.GetSection<T>();
            }
            catch (Exception ex)
            {
                AssertExceptionIsAllowed(ex);
            }
            
            return config;
        }
        
        /// <summary> Allow 'Not Found' Exception </summary>
        private static void AssertExceptionIsAllowed(Exception ex)
        {
            string message                 = ex                .Message ?? "";
            string innerMessage            = ex.InnerException?.Message ?? "";

            const string allowedStart1     = "Configuration section";
            const string allowedContains1  = "not found.";
                                          
            bool   messageIsAllowed       = message     .StartsWith(allowedStart1) && message     .Contains(allowedContains1);
            bool   innerMessageIsAllowed  = innerMessage.StartsWith(allowedStart1) && innerMessage.Contains(allowedContains1);

            if (messageIsAllowed) return;
            if (innerMessageIsAllowed) return;

            const string allowedStart2     = "Unrecognized configuration section";

            bool   messageIsAllowed2      = message     .StartsWith(allowedStart2);
            bool   innerMessageIsAllowed2 = innerMessage.StartsWith(allowedStart2);

            if (messageIsAllowed2) return;
            if (innerMessageIsAllowed2) return;

            throw new Exception(
                $"Exception message only allowed to start with '{allowedStart1}' and end with '{allowedContains1}' " +
                $"OR start with '{allowedStart2}'.", ex);
        }
    }
}