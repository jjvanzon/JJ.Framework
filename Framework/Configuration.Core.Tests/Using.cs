// ReSharper disable EmptyNamespace
// ReSharper disable RedundantUsingDirective.Global
global using System.IO;
global using System.Reflection;
global using System.Xml.Serialization;
global using Microsoft.VisualStudio.TestTools.UnitTesting;
global using JJ.Framework.Exceptions.Core;
global using JJ.Framework.Logging.Core;
global using JJ.Framework.Logging.Core.Loggers;
global using JJ.Framework.Logging.Core.Mappers;
global using JJ.Framework.Configuration.Core.Tests.Mappings;
global using JJ.Framework.Configuration.Core.Tests.docs;
global using JJ.Framework.Configuration.Core.Tests.Dummy;
global using JJ.Framework.Configuration.Core.Package.Tests.Dummy;
global using JJ.Framework.Configuration.Core.MSBuild.TestBase;
global using JJ.Framework.Reflection.Core;
global using static System.IO.File;
global using static System.Reflection.Assembly;
global using static JJ.Framework.IO.Legacy.StreamHelper;
global using static JJ.Framework.Testing.Core.AssertCore;
global using static JJ.Framework.Configuration.Core.CustomConfigManagerCore;
global using static JJ.Framework.Configuration.Core.Tests.Mappings.AudioFileFormatEnum;
global using static JJ.Framework.Configuration.Core.Tests.Mappings.InterpolationTypeEnum;
global using static JJ.Framework.Configuration.Core.Tests.Mappings.TimeOutActionEnum;

// Compensate for missing namespaces in certain project variants.
namespace JJ.Framework.Configuration.Core.Tests.Dummy { }
namespace JJ.Framework.Configuration.Core.Package.Tests.Dummy { }
