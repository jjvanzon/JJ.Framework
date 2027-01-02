// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Use short static

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static partial class Converter
{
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
    {
        //ThrowIfNull(destType);

        // Convert null to null
        if (source == null) 
            return default; // TODO: Does not work between structs and reference types e.g. object? => short?
            
        // Convert to object
        if (typeof(TDest) == typeof(object))
            return (TDest)source;

        //Type sourceType = source.GetType();

        // Convert to base or interface
        if (source is TDest dest)
            return dest;

        // Parse
        if (source is string str)
            return Converter.Parse<TDest>(str, formatProvider, numberStyles)!;

        // Use IConvertible
        if (source is IConvertible)
            return (TDest)Convert.ChangeType(source, typeof(TDest), formatProvider);

        throw new Exception($"Value could not be converted from {source.GetType().FullName} to {typeof(TDest).FullName}.");
    }

    private static TDest? Parse<TDest>(string input, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        ThrowIfNull(formatProvider);

        Type? underlying = Nullable.GetUnderlyingType(typeof(TDest));
        if (underlying != null)
        {
            if (IsNullOrWhiteSpace(input))
                return default;
            
            type = underlying;
        }

        if (typeof(TDest).IsEnum)
            return ParseEnum<TDest>(input, formatProvider);

        if (typeof(TDest) == typeof(Guid))
            return (TDest)ConverterUtil.ParseGuid(input);

        if (typeof(TDest) == typeof(DateTime))
            return (TDest)DateTime.Parse(input, formatProvider);

        if (typeof(TDest) == typeof(DateTimeOffset))
            return (TDest)DateTimeOffset.Parse(input, formatProvider);

        input = RemoveWhiteSpace(input); 

        if (typeof(TDest) == typeof(byte))
            return byte.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(sbyte))
            return sbyte.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(short))
            return short.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(ushort))
            return (TDest)ushort.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(int))
            return (TDest)int.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(uint))
            return (TDest)uint.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(long))
            return (TDest)long.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(ulong))
            return (TDest)ulong.Parse(input, numberStyles, formatProvider);

        #if NET7_0_OR_GREATER

        if (typeof(TDest) == typeof(Int128))
           return Int128.Parse(input, numberStyles, formatProvider);

        if (type == typeof(UInt128))
           return UInt128.Parse(input, numberStyles, formatProvider);

        #endif

        #if NET5_0_OR_GREATER

        if (typeof(TDest) == typeof(Half))
           return Half.Parse(input, formatProvider);

        #endif

        if (typeof(TDest) == typeof(decimal))
            return (TDest)decimal.Parse(input, numberStyles, formatProvider);

        if (typeof(TDest) == typeof(TimeSpan))
            return (TDest)TimeSpan.Parse(input, formatProvider);

        #if NET6_0_OR_GREATER

        if (typeof(TDest) == typeof(DateOnly))
            return DateOnly.Parse(input, formatProvider);

        if (typeof(TDest) == typeof(TimeOnly))
            return TimeOnly.Parse(input,  formatProvider);

        #endif

        if (typeof(TDest) == typeof(bool))
            return bool.Parse(input);

        if (typeof(TDest) == typeof(IntPtr))
        {
            long number = long.Parse(input, numberStyles, formatProvider);
            return (TDest)(new IntPtr(number));
        }

        if (typeof(TDest) == typeof(UIntPtr))
        {
            ulong number = ulong.Parse(input, numberStyles, formatProvider);
            return (TDest)(new UIntPtr(number));
        }

        return (TDest)Convert.ChangeType(input, typeof(TDest), formatProvider);
    }

    private static TDest ParseEnum<TDest>(string input, Type type, IFormatProvider formatProvider)
        where TDest: notnull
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

        #if NET6_0_OR_GREATER
            TDest val = Enum.Parse<TDest>(input, ignoreCase: true);
            bool isDefined = Enum.IsDefined<TDest>(val);
        #else
            object val = Enum.Parse(type, input, ignoreCase: true);
            bool isDefined = Enum.IsDefined(type, val);
        #endif

        if (!isDefined)
        {
            throw new Exception($"{type.Name} value {val} not valid.");
        }

        return val;
    }
}