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
        string expectedDescriptor = FormatValue(expected);
        string actualDescriptor   = FormatValue(actual);

        // Same ToString?: Include Type info...
        if (expectedDescriptor == actualDescriptor)
        {
            var expectedType = GetTypeOrDefault(expected);
            var actualType   = GetTypeOrDefault(actual);
            // ... unless it's the same too.
            if (expectedType != actualType)
            {
                if (expected != null) expectedDescriptor = FormatType(expectedType) + " " + expectedDescriptor;
                if (actual   != null) actualDescriptor   = FormatType(actualType)   + " " + actualDescriptor;
            }
        }

        expectedDescriptor = "Expected: " + expectedDescriptor;
        actualDescriptor   = "Actual: " + actualDescriptor;
         
        string joined = Join(", ", expectedDescriptor, actualDescriptor, message);
        return $"{methodName} failed. {joined}";
    }

    private static string FormatValue<T>(T val) 
        => $"{val?.ToString() ?? "null"}";

    private static Type GetTypeOrDefault(object? obj) 
        => obj?.GetType() ?? typeof(object);

    private static string FormatType(Type type)
        => type.ToString().CutLeft("System.");

    private static string GetFailureMessage(string methodName, string message)
    {
        string separator = Has(message) ? " " : "";

        return $"{methodName} failed.{separator}{message}";
    }
}
