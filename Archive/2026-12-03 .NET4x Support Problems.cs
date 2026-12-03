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

CI filter removed from Test Task Group:

```
!**\net4*\**
```