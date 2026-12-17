// ReSharper disable EmptyNamespace
// ReSharper disable RedundantUsingDirective.Global

global using System;
global using System.Reflection;
global using System.Diagnostics;
global using System.Text.RegularExpressions;
global using System.Configuration;
global using Microsoft.VisualStudio.TestTools.UnitTesting;
global using JJ.Framework.Reflection.Core;
global using JJ.Framework.Exceptions.Core;
global using JJ.Framework.Configuration.Core.MSBuild.Tests;
global using JJ.Framework.Configuration.Legacy.MSBuild.Tests.Dummy;
global using JJ.Framework.Configuration.Legacy.MSBuild.Package.Tests.Dummy;
global using static System.IO.File;
global using static System.Reflection.Assembly;
global using static System.Environment;
global using static System.IO.Path;

// Compensate for missing namespaces in certain project variants.
namespace JJ.Framework.Configuration.Core.MSBuild.Tests { }
namespace JJ.Framework.Configuration.Legacy.MSBuild.Tests.Dummy { }
namespace JJ.Framework.Configuration.Legacy.MSBuild.Package.Tests.Dummy { }
namespace JJ.Framework.Exceptions.Core { }
namespace JJ.Framework.Reflection.Core { }