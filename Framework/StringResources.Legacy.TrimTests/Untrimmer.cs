// ReSharper disable UnusedType.Global
// ReSharper disable UnusedVariable

namespace JJ.Framework.StringResources.Legacy.TrimTests;

internal static class Untrimmer
{

    [NoTrim(All, typeof(CommonTitles))] // Temporary for debugging
    public static void Untrim()
    {
        //string[] preserve = 
        //[
        //    CommonTitles.LogIn
        //];
    }
}
