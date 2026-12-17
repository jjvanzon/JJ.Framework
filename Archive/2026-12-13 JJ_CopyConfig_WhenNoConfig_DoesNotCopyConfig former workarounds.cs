
        // TODO: Behavior inconsistent in NCrunch. Not sure why.
        //#if !NCRUNCH
        //    #if NET5_0_OR_GREATER
        //        // .NET 5+ does not auto-create the config again, so should not exist.
        //        IsFalse(Exists(_destAssemblyConfigFilePath));
        //        // TODO: Enable once JJ.Framework.Configuration.Core.MSBuild.Tests.Dummy has an implementation.
        //        //Throws(DotNetTest); 
        //    #else
        //        // .NET 4x somehow creates a config upon build.
        //        // TODO: Figure out why.
        //        IsTrue(Exists(_destAssemblyConfigFilePath));
        //        // TODO: Enable once JJ.Framework.Configuration.Core.MSBuild.Tests.Dummy has an implementation.
        //        //DotNetTest(); 
        //    #endif
        //#endif
