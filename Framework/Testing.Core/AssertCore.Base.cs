// ReSharper disable RedundantBoolCompare
// ReSharper disable UseSymbolAlias
namespace JJ.Framework.Testing.Core;

public static partial class AssertCore
{
    // Generalized Methods

    private static void Check<T>(
        T expected, T actual, string message,
        Func<T, bool> condition, [Caller] string methodName = "")
        => Check(expected, actual, message, () => condition(actual), methodName);

    private static void Check<T>(
        T expected, T actual, string message,
        Func<bool> condition, [Caller] string methodName = "")
    {
        if (!condition())
        {
            message = FormatTestedExpressionMessage(message);
            string fullMessage = GetExpectedActualMessage(methodName, expected, actual, message);
            throw new Exception(fullMessage);
        }
    }

    private static void Check(
        bool condition, string message, [Caller] string methodName = "")
    {
        if (!condition)
        {
            message = FormatTestedExpressionMessage(message);
            string fullMessage = GetFailureMessage(methodName, message);
            throw new Exception(fullMessage);
        }
    }

    // Message Formatting

    private static string FormatTestedExpressionMessage(string messageOrExpression) 
        => Has(messageOrExpression) ? $"Tested: '{messageOrExpression}'." : "";

    private static string GetExpectedActualMessage<T>(string methodName, T expected, T actual, string message)
    {
        string expectedDescriptor = $"{expected?.ToString() ?? "null"}";
        string actualDescriptor   = $"{actual?.ToString() ?? "null"}";

        // Same ToString? Include Type info.
        if (expectedDescriptor == actualDescriptor)
        {
            if (expected != null) expectedDescriptor = FormatType(expected) + " " + expectedDescriptor;
            if (actual   != null) actualDescriptor   = FormatType(actual)   + " " + actualDescriptor;
        }

        expectedDescriptor = "Expected: " + expectedDescriptor;
        actualDescriptor   = "Actual: " + actualDescriptor;
         
        string joined = Join(", ", expectedDescriptor, actualDescriptor, message);
        return $"{methodName} failed. {joined}";
    }

    private static string FormatType(object? obj)
    {
        Type type = obj?.GetType() ?? typeof(object);
        return FormatType(type);
    }

    private static string FormatType(Type type)
    {
        return type.ToString().CutLeft("System.");
    }
    
    private static string GetFailureMessage(string methodName, string message)
    {
        string separator = Has(message) ? " " : "";

        return $"{methodName} failed.{separator}{message}";
    }
}
