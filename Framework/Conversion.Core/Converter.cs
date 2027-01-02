// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Static qualifier

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static class Converter
{
    // TODO: Struct variants somehow.
    // TODO: Prevent boxing / unboxing
    // TODO: Literally implement <T> variants instead of delegating to (slower) Type-based ones (even when 2 copies of logic are required).
    // TODO: <TSource, TDest> variant.

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source)
        => (TDest?)To(source, typeof(TDest), GetCurrentCulture());
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, IFormatProvider formatProvider)
        => (TDest?)To(source, typeof(TDest), formatProvider, Any);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, NumberStyles numberStyles)
        => (TDest?)To(source, typeof(TDest), GetCurrentCulture(), numberStyles);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, IFormatProvider formatProvider, NumberStyles numberStyles)
        => (TDest?)To(source, typeof(TDest), formatProvider, numberStyles);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType)
        => To(source, destType, GetCurrentCulture(), Any);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, IFormatProvider formatProvider)
        => To(source, destType, formatProvider, Any);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, NumberStyles numberStyles)
        => To(source, destType, GetCurrentCulture(), numberStyles);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        ThrowIfNull(destType);

        // Convert null to null
        if (source == null) 
            return null; // TODO: Does not work between structs and reference types e.g. object? => short?
            
        // Convert to object
        if (destType == typeof(object))
            return source;

        Type sourceType = source.GetType();

        // Convert to base or interface
        if (destType.IsAssignableFrom(sourceType))
            return source;

        // Parse
        if (source is string str)
            return Converter.Parse(str, destType, formatProvider)!;

        // Use IConvertible
        if (source is IConvertible)
            return Convert.ChangeType(source, destType, formatProvider);

        throw new Exception($"Value could not be converted from {sourceType.FullName} to {destType.FullName}.");
    }

    private static object? Parse(string input, Type type, IFormatProvider formatProvider, NumberStyles numberStyles = Any)
    {
        ThrowIfNull(formatProvider);

        Type? underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
        {
            if (IsNullOrWhiteSpace(input))
                return null;
            
            type = underlying;
        }

        if (type.IsEnum)
            return ParseEnum(input, type, formatProvider);

        if (type == typeof(Guid))
            return ParseGuid(input);

        if (type == typeof(DateTime))
            return DateTime.Parse(input, formatProvider);

        if (type == typeof(DateTimeOffset))
            return DateTimeOffset.Parse(input, formatProvider);

        input = RemoveWhiteSpace(input); 

        if (type == typeof(byte))
            return byte.Parse(input, numberStyles, formatProvider);

        if (type == typeof(sbyte))
            return sbyte.Parse(input, numberStyles, formatProvider);

        if (type == typeof(short))
            return short.Parse(input, numberStyles, formatProvider);

        if (type == typeof(ushort))
            return ushort.Parse(input, numberStyles, formatProvider);

        if (type == typeof(int))
            return int.Parse(input, numberStyles, formatProvider);

        if (type == typeof(uint))
            return uint.Parse(input, numberStyles, formatProvider);

        if (type == typeof(long))
            return long.Parse(input, numberStyles, formatProvider);

        if (type == typeof(ulong))
            return ulong.Parse(input, numberStyles, formatProvider);

        #if NET7_0_OR_GREATER

        if (type == typeof(Int128))
           return Int128.Parse(input, numberStyles, formatProvider);

        if (type == typeof(UInt128))
           return UInt128.Parse(input, numberStyles, formatProvider);

        #endif

        #if NET5_0_OR_GREATER

        if (type == typeof(Half))
           return Half.Parse(input, formatProvider);

        #endif

        if (type == typeof(decimal))
            return decimal.Parse(input, numberStyles, formatProvider);

        if (type == typeof(TimeSpan))
            return TimeSpan.Parse(input, formatProvider);

        #if NET6_0_OR_GREATER

        if (type == typeof(DateOnly))
            return DateOnly.Parse(input, formatProvider);

        if (type == typeof(TimeOnly))
            return TimeOnly.Parse(input,  formatProvider);

        #endif

        if (type == typeof(bool))
            return bool.Parse(input);

        if (type == typeof(IntPtr))
        {
            long number = long.Parse(input, numberStyles, formatProvider);
            return new IntPtr(number);
        }

        if (type == typeof(UIntPtr))
        {
            ulong number = ulong.Parse(input, numberStyles, formatProvider);
            return new UIntPtr(number);
        }

        return Convert.ChangeType(input, type, formatProvider);
    }

    private static object ParseEnum(string input, Type type, IFormatProvider formatProvider)
    {
        // Remove trailing zeroes and other number formatting not accepted by Enum.Parse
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

        object val = Enum.Parse(type, input, ignoreCase: true);
        if (!Enum.IsDefined(type, val))
        {
            throw new Exception($"{type.Name} value {val} not valid.");
        }
        return val;
    }

    private static Guid ParseGuid(string input)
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

    private static string StripGuid(string? input)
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
}