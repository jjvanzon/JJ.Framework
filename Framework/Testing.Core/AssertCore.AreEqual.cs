// ReSharper disable RedundantBoolCompare

namespace JJ.Framework.Testing.Core;

public static partial class AssertCore
{
    // Prios - Overload with explicitly passed message comes first, which includes the argument expression as well.

    // AreEqual

    // TODO: Conversion between literal int and nullable short not resolved. Same value throws assertion error.

    public static void AreEqual(object? expected, object? actual, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression, () => Equals(expected, actual));
    
    [Prio(1)]
    public static void AreEqual(object? expected, object? actual, string message, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression + " " + message, () => Equals(expected, actual));
    
    public static void AreEqual<T>(T expected, T actual, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression, () => Equals(expected, actual));

    [Prio(1)]
    public static void AreEqual<T>(T expected, T actual, string message, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression + " " + message, () => Equals(expected, actual));

    // NotEqual
    
    public static void NotEqual(object expected, object actual, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression, () => !Equals(expected, actual));

    [Prio(1)]
    public static void NotEqual(object expected, object actual, string message, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression + " " + message, () => !Equals(expected, actual));

    public static void NotEqual<T>(T expected, T actual, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression, () => !Equals(expected, actual));

    [Prio(1)]
    public static void NotEqual<T>(T expected, T actual, string message, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression + " " + message, () => !Equals(expected, actual));
    
    public static void AreNotEqual(object expected, object actual, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression, () => !Equals(expected, actual));

    [Prio(1)]
    public static void AreNotEqual(object expected, object actual, string message, [ArgExpress(nameof(actual))] string expression = "") 
        => Check(expected, actual, expression + " " + message, () => !Equals(expected, actual));
    
    public static void AreNotEqual<T>(T expected, T actual, [ArgExpress(nameof(actual))] string expression = "")
        => Check(expected, actual, expression, () => !Equals(expected, actual));

    [Prio(1)]
    public static void AreNotEqual<T>(T expected, T actual, string message, [ArgExpress(nameof(actual))] string expression = "")
        => Check(expected, actual, expression + " " + message, () => !Equals(expected, actual));
    
    // With Delta

    /// <inheritdoc cref="_deltadirection" />
    public static void AreEqual(
        int expected, int actual, int delta, 
        DeltaDirectionEnum direction = DeltaDirectionEnum.None, [ArgExpress(nameof(actual))] string actualExpression = "")
    {
        // Allow negatives to trigger Downward direction automatically
        if (delta < 0 && direction == default) direction = Down;

        if (direction == DeltaDirectionEnum.None)
        {
            Check(expected, actual, actualExpression, actual => Abs(actual - expected) <= delta);
        }
        else if (direction == Up)
        {
            Check(expected, actual, actualExpression, actual => actual - expected >= 0 && Abs(actual - expected) <= delta);   
        }
        else if (direction == Down)
        {
            Check(expected, actual, actualExpression, actual => actual - expected <= 0 && Abs(actual - expected) <= Abs(delta));   
        }
        else
        {
            throw new ValueNotSupportedException(direction);
        }
    }
      
    /// <inheritdoc cref="_deltadirection" />
    public static void AreEqual(
        double expected, double actual, double delta, 
        DeltaDirectionEnum direction = DeltaDirectionEnum.None, [ArgExpress(nameof(actual))] string actualExpression = "")
    {
        // Allow negatives to trigger Downward direction automatically
        if (delta < 0 && direction == default) direction = Down;

        if (direction == DeltaDirectionEnum.None)
        {
            Check(expected, actual, actualExpression, actual => Abs(actual - expected) <= delta);
        }
        else if (direction == Up)
        {
            Check(expected, actual, actualExpression, actual => actual - expected >= 0 && Abs(actual - expected) <= delta);   
        }
        else if (direction == Down)
        {
            Check(expected, actual, actualExpression, actual => actual - expected <= 0 && Abs(actual - expected) <= Abs(delta));   
        }
        else
        {
            throw new ValueNotSupportedException(direction);
        }
    }
}
