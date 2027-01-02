// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Use short static

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static partial class Converter
{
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
            return default; // TODO: Does not work between structs and reference types e.g. object? => short?
            
        // Convert to object
        if (destType == typeof(object))
            return source;

        Type sourceType = source.GetType();

        // Convert to base or interface
        if (destType.IsAssignableFrom(sourceType))
            return source;

        // Parse
        if (source is string str)
            return Parse_WithNullable(str, destType, formatProvider, numberStyles)!;

        // Use IConvertible
        if (source is IConvertible)
            return Convert.ChangeType(source, destType, formatProvider);

        throw new Exception($"Value could not be converted from {sourceType.FullName} to {destType.FullName}.");
    }

    private static object? Parse_WithNullable(string input, Type type, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        Type? underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
        {
            if (IsNullOrWhiteSpace(input))
                return default;
            
            type = underlying;
        }

        return Parse_NonNullable(input, type, formatProvider, numberStyles);
    }

    private static object Parse_NonNullable(string input, Type type, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        ThrowIfNull(formatProvider);

        if (type.IsEnum)
            return ParseEnum(input, type, formatProvider);

        if (type == typeof(Guid))
            return ConverterUtil.ParseGuid(input);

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

        if (type == typeof(float))
            return float.Parse(input, numberStyles, formatProvider);

        if (type == typeof(double))
            return double.Parse(input, numberStyles, formatProvider);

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
        input = StripNumForEnum(input, formatProvider);

        object val = Enum.Parse(type, input, ignoreCase: true);
        if (!Enum.IsDefined(type, val))
        {
            throw new Exception($"{type.Name} value {val} not valid.");
        }
        return val;
    }
}