using System.Runtime.CompilerServices;

namespace JJ.Framework.Conversion.Core;

internal static class ConverterUtil
{
    public static Guid ParseGuid(string input)
    {
        input = StripGuid(input);
        
        ThrowIf(IsNullOrWhiteSpace(input));

        if (input.All(x => x == '0')) return Guid.Empty;

        if (input.Length != 32)
        {
            throw new Exception("Guid with wrong amount of digits.");
        }

        return new Guid(input);
    }

    public static string StripGuid(string? input)
    {
        if (input == null) 
            return "";

        var outChars = new char[input.Length];

        int j = 0;
        for (int i = 0; i < input.Length; i++)
        {
            char chr = input[i];

            if (chr == '-' ||
                chr == '{' ||
                chr == '}' ||
                chr == '.' ||
                char.IsWhiteSpace(chr))
                continue;

            outChars[j] = chr;
            j++;
        }

        return new string(outChars, 0, j);
    }

    /// <summary>
    /// Remove trailing zeroes and other number formatting not accepted by Enum.Parse.
    /// </summary>
    public static string StripNumForEnum(string input, IFormatProvider formatProvider)
    {
        try
        {
            // TODO: Don't try-catch. Use tolerant form yet to program
            decimal underlyingVal = input.To<decimal>(formatProvider); // Decimal fits all possible underlying integral enum types.
            input = underlyingVal.ToString("0.############################", formatProvider); // Removes number styles not accepted by Enum.Parse.
        }
        catch
        {
            // Ignore
        }

        return input;
    }

    public static TDest CastNoBox<TValue, TDest>(TValue value)
        where TValue : struct
    {
        if (typeof(TDest) == typeof(TValue))
            return Unsafe.As<TValue, TDest>(ref value);

        if (Nullable.GetUnderlyingType(typeof(TDest)) == typeof(TValue))
        {
            TValue? nullable = value;
            return Unsafe.As<TValue?, TDest>(ref nullable);
        }

        throw new InvalidOperationException($"Parsed value of type {typeof(TValue)} does not match destination type {typeof(TDest)}.");
    }
}