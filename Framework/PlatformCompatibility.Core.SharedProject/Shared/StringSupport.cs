internal static class StringSupport
{
    #if NETSTANDARD2_0
    public static bool Contains(this string input, string value, System.StringComparison comparisonType)
    {
        return input.IndexOf(value, comparisonType) != -1;
    }
    #endif

    //#if NETSTANDARD2_0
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
}