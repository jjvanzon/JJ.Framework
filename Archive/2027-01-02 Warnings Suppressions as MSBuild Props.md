
```xml


  <!-- Warnings Disabled for Tests -->
  <PropertyGroup Condition="$(IsTest) Or $(IsTrimTest)">
    <NoWarn>$(NoWarn);CS0219</NoWarn> <!--Unused local variable-->
    <NoWarn>$(NoWarn);CS0414</NoWarn> <!--Field is assigned but its value is never used-->
    <NoWarn>$(NoWarn);IDE0060</NoWarn> <!--Unused parameter-->
    <NoWarn>$(NoWarn);IDE0004</NoWarn> <!--Unnecessary cast-->
    <NoWarn>$(NoWarn);IDE0051</NoWarn> <!--Unused private members-->
    <NoWarn>$(NoWarn);CS0067</NoWarn> <!--Event never invoked-->
    <NoWarn>$(NoWarn);CS0649</NoWarn> <!--Field never assigned-->
    <NoWarn>$(NoWarn);IDE0032</NoWarn> <!--Use auto-property-->
    <NoWarn>$(NoWarn);CA2263</NoWarn> <!--Prefer type arg-->
    <NoWarn>$(NoWarn);CS0169</NoWarn> <!--Field is never used-->
    <NoWarn>$(NoWarn);CS0162</NoWarn> <!--Unreachable code-->
    <NoWarn>$(NoWarn);IDE0044</NoWarn><!--Field can be readonly-->
  </PropertyGroup>
```