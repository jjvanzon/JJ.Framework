.NET4x Support Problems
=======================

```xml
<TargetFrameworks Condition="$(IsNCrunch)">net10.0;net5.0;net461;net48;net462</TargetFrameworks> <!-- NCrunch Tests 3 TFMs + ones that error in VS Test Explorer -->
    <TargetFrameworks Condition="!$(IsNCrunch) And $(IsTest)">net10.0;net9.0;net8.0;net7.0;net6.0;net5.0;net461</TargetFrameworks> <!-- net48;net462 error out in VS Test Explorer -->

  <!-- Attempt at solving Test Explorer failure of net462;net48 tests with System.Memory conflict over trivial Span-based Contains method. -->
  <runtime>
    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
      <dependentAssembly>
        <assemblyIdentity name="System.Memory" publicKeyToken="cc7b13ffcd2ddd51" culture="neutral" />
        <bindingRedirect oldVersion="0.0.0.0-4.0.1.1" newVersion="4.0.1.1" />
      </dependentAssembly>
    </assemblyBinding>
  </runtime>
```

```cs
          //var isRebuild = Has(rebuildArg) && args.IndexOf(rebuildArg, OrdinalIgnoreCase) != -1;

        // TODO: Apply comparison type
        //return input.Contains(value);
        //return input.IndexOf(comparisonType) != -1;
```

```cs

    //#if NETSTANDARD2_0
    //#if NET48
    //public static string TrimEnd(this string input)
    //{
    //    return input.TrimEnd(null);
    //}
    //#endif

    //#if NET48
    //public static string TrimEnd(this string input)
    //{
    //    int i;
    //    for (i = input.Length - 1; i <= 0; i--)
    //    {
    //        char chr = input[i];
    //        if (!System.Char.IsWhiteSpace(chr))
    //        {
    //            break;
    //        }
    //    }
    //    return input.Substring(0, i + 1);
    //}
    //#endif

    //#if NETSTANDARD2_0

    //public static string[] Split(this string str, string sep, StringSplitOptions opt)
    //{
    //    return str.Split(sep)
    //}
    //#endif
```

```cs
        //#if NETFRAMEWORK || NETSTANDARD2_0
        //#endif
```


```cmd
/Framework:.NETFramework,Version=v4.8 

dotnet test JJ.Framework.slnx -v:normal --no-build -c:Release

"C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" "D:\AzurePipelines\Agent1\_work\1\s\Framework\Common.Core.Tests\bin\Release\net462\JJ.Framework.Common.Core.Tests.dll"
```


```xml

    <!--<PackageReference Condition="'$(TargetFramework)'!='net461'" Include="System.Configuration.ConfigurationManager" Version="11.0.0" />-->

  <!-- Awkwardly Include Microsoft's ConfigurationManager package. -->
  <ItemGroup Condition="'$(TargetFramework)'!='net461'">
    <!-- PrivateAssets="all" prevents leakage upstream
         conflicting with classic System.Configuration (.NET Framework / pre-.NET5 builds). -->
    <PackageReference Include="System.Configuration.ConfigurationManager" Version="11.0.0" PrivateAssets="all" />
  </ItemGroup>

PrivateAssets="all" 
```

```cs


                        //#if NET461

                            //throw new Exception(String.Format(
                            //    "Configuration section '{0}' not found. " + 
                            //    "AppDomain.CurrentDomain?.SetupInformation?.ConfigurationFile = {1}", 
                            //    sectionName, configurationFile));
```


JJ.Framework.Configuration.Legacy.Tests.csproj:

```xml
    <!--<Reference Condition="$(IsNet4x)" Include="System.Configuration" />-->
    <!--<Reference Condition="$(IsNet461)" Include="System.Configuration" />-->
    <!--<PackageReference Condition="!$(IsNet4x)" Include="System.Configuration.ConfigurationManager" Version="11.0.0" />-->

    <TargetFrameworks Condition="!$(IsNCrunch)">net10.0;net9.0;net8.0;net7.0;net6.0;net5.0;net48;net462</TargetFrameworks> <!-- System.Configuration + net461 + VSTest = disaster -->
    <TargetFrameworks Condition="$(IsNCrunch)">net10.0;net5.0;net461</TargetFrameworks> <!-- NCrunch Tests 3 TFMs -->
```