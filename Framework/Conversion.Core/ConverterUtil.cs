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