```xml  
  <!-- Manage Legacy code namespace expectations -->
  <PropertyGroup>
    <!-- Legacy code freeze dictates this name for configuration section resolution. -->
    <AssemblyName>JJ.Framework.Configuration.Tests</AssemblyName>
    <!-- Then this is required for the EmbeddedResources to use that assembly name. -->
    <RootNamespace>JJ.Framework.Configuration.Tests</RootNamespace>
     <!-- Then squelch warning Namespace != Folder -->
    <NoWarn>$(NoWarn);IDE0130</NoWarn>
  </PropertyGroup>

<EmbeddedResource Include="..\Configuration.Legacy.MSBuild.Tests.Dummy\JJ.Framework.Configuration.Legacy.MSBuild.Tests.Dummy.csproj" Link="TestResources\JJ.Framework.Configuration.MSBuild.TestBase.Dummy.csproj" />

  
  <!-- Manage Legacy code namespace expectations -->
  <PropertyGroup>
    <!-- Legacy code expects this name for configuration section resolution. -->
    <AssemblyName>JJ.Framework.Configuration.Tests</AssemblyName>
    <!-- Then this is required for the EmbeddedResources to use that assembly name. -->
    <RootNamespace>JJ.Framework.Configuration.Tests</RootNamespace>
     <!-- Then squelch warning Namespace != Folder -->
    <NoWarn>$(NoWarn);IDE0130</NoWarn>
  </PropertyGroup>

    <EmbeddedResource Include="..\Configuration.Legacy.MSBuild.Package.Tests.Dummy\JJ.Framework.Configuration.Legacy.MSBuild.Package.Tests.Dummy.csproj" Link="TestResources\JJ.Framework.Configuration.MSBuild.TestBase.Dummy.csproj" />


      
  <!-- TODO: This namespace hack shouldn't apply to Core project variants. -->
  
  <!-- Manage Legacy code namespace expectations -->
  <PropertyGroup>
    <!-- Legacy code freeze dictates this name for configuration section resolution. -->
    <AssemblyName>JJ.Framework.Configuration.Tests</AssemblyName>
    <!-- Then this is required for the EmbeddedResources to use that assembly name. -->
    <RootNamespace>JJ.Framework.Configuration.Tests</RootNamespace>
     <!-- Then squelch warning Namespace != Folder -->
    <NoWarn>$(NoWarn);IDE0130</NoWarn>
  </PropertyGroup>
```

```cs

    // The base namespace JJ.Framework.Configuration.Tests needs to be used
    // (without ".Legacy" in it).
    // Legacy code expects it
    // for config section resolution 
    // which trickles down to resource names, 
    // and csproj and dll config file names.
```