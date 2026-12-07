// ReSharper disable EmptyNamespace
// ReSharper disable RedundantUsingDirective.Global

global using System.Reflection;
global using System.Diagnostics;
global using System.Text.RegularExpressions;
global using System.Configuration;
global using Microsoft.VisualStudio.TestTools.UnitTesting;
global using JJ.Framework.Reflection.Core;
global using JJ.Framework.Exceptions.Core;
global using JJ.Framework.Configuration.Core.MSBuild.TestBase;
global using JJ.Framework.Configuration.Legacy.Tests.Dummy;
global using JJ.Framework.Configuration.Legacy.Package.Tests.Dummy;
global using static System.IO.File;
global using static System.Reflection.Assembly;

// Compensate for missing namespaces in certain project variants.
namespace JJ.Framework.Configuration.Core.MSBuild.TestBase { }
namespace JJ.Framework.Configuration.Legacy.Tests.Dummy { }
namespace JJ.Framework.Configuration.Legacy.Package.Tests.Dummy { }
namespace JJ.Framework.Exceptions.Core { }
namespace JJ.Framework.Reflection.Core { }