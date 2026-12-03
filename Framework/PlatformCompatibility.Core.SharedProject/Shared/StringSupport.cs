internal static class StringSupport
{
    #if NETSTANDARD2_0
    public static bool Contains(this string input, string value, System.StringComparison comparisonType)
    {
        return input.IndexOf(value, comparisonType) != -1;
    }
    #endif
}