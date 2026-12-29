namespace JJ.Framework.Testing.Core
{
    internal static class DebuggerDisplayFormatter
    {
        internal static string DebuggerDisplay<T>(CaseBase<T> testCase) where T : struct
            => "{Case} " + Coalesce(testCase, "<empty>");

        internal static string DebuggerDisplay<T>(CaseProp<T> caseProp) where T : struct
            => "{" + nameof(CaseProp<>) + "} " + Coalesce(caseProp, "<empty>");
        
        internal static string DebuggerDisplay<T>(NullyPair<T> values) where T : struct
        {
            return "{" + nameof(NullyPair<>) + "} " + Coalesce(values, "<empty>");
        }
    }
}
