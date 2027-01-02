// ReSharper disable UseSymbolAlias

using System.Runtime.CompilerServices;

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

        Type type = typeof(TDest);
        Type? underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
        {
            if (IsNullOrWhiteSpace(input))
                return default;

            type = underlying;
        }

        if (type.IsEnum)
            return (TDest)ParseEnum(input, type, formatProvider);

        if (type == typeof(Guid))
            return CastNoBox<Guid, TDest>(ConverterUtil.ParseGuid(input));

        if (type == typeof(DateTime))
            return CastNoBox<DateTime, TDest>(DateTime.Parse(input, formatProvider));

        if (type == typeof(DateTimeOffset))
            return CastNoBox<DateTimeOffset, TDest>(DateTimeOffset.Parse(input, formatProvider));

        input = RemoveWhiteSpace(input);

        if (type == typeof(byte))
            return CastNoBox<byte, TDest>(byte.Parse(input, numberStyles, formatProvider));

        if (type == typeof(sbyte))
            return CastNoBox<sbyte, TDest>(sbyte.Parse(input, numberStyles, formatProvider));

        if (type == typeof(short))
            return CastNoBox<short, TDest>(short.Parse(input, numberStyles, formatProvider));

        if (type == typeof(ushort))
            return CastNoBox<ushort, TDest>(ushort.Parse(input, numberStyles, formatProvider));

        if (type == typeof(int))
            return CastNoBox<int, TDest>(int.Parse(input, numberStyles, formatProvider));

        if (type == typeof(uint))
            return CastNoBox<uint, TDest>(uint.Parse(input, numberStyles, formatProvider));

        if (type == typeof(long))
            return CastNoBox<long, TDest>(long.Parse(input, numberStyles, formatProvider));

        if (type == typeof(ulong))
            return CastNoBox<ulong, TDest>(ulong.Parse(input, numberStyles, formatProvider));

        #if NET7_0_OR_GREATER

        if (type == typeof(Int128))
            return CastNoBox<Int128, TDest>(Int128.Parse(input, numberStyles, formatProvider));

        if (type == typeof(UInt128))
            return CastNoBox<UInt128, TDest>(UInt128.Parse(input, numberStyles, formatProvider));

        #endif

        #if NET5_0_OR_GREATER

        if (type == typeof(Half))
            return CastNoBox<Half, TDest>(Half.Parse(input, formatProvider));

        #endif

        if (type == typeof(float))
            return CastNoBox<float, TDest>(Convert.ToSingle(input, formatProvider));

        if (type == typeof(double))
            return CastNoBox<double, TDest>(Convert.ToDouble(input, formatProvider));

        if (type == typeof(char))
            return CastNoBox<char, TDest>(Convert.ToChar(input, formatProvider));

        if (type == typeof(decimal))
            return CastNoBox<decimal, TDest>(decimal.Parse(input, numberStyles, formatProvider));

        if (type == typeof(TimeSpan))
            return CastNoBox<TimeSpan, TDest>(TimeSpan.Parse(input, formatProvider));

        #if NET6_0_OR_GREATER

        if (type == typeof(DateOnly))
            return CastNoBox<DateOnly, TDest>(DateOnly.Parse(input, formatProvider));

        if (type == typeof(TimeOnly))
            return CastNoBox<TimeOnly, TDest>(TimeOnly.Parse(input, formatProvider));

        #endif

        if (type == typeof(bool))
            return CastNoBox<bool, TDest>(bool.Parse(input));

        if (type == typeof(IntPtr))
        {
            long number = long.Parse(input, numberStyles, formatProvider);
            return CastNoBox<IntPtr, TDest>(new IntPtr(number));
        }

        if (type == typeof(UIntPtr))
        {
            ulong number = ulong.Parse(input, numberStyles, formatProvider);
            return CastNoBox<UIntPtr, TDest>(new UIntPtr(number));
        }

        return (TDest)Convert.ChangeType(input, type, formatProvider);
    }

    private static TDest ParseEnumGeneric<TDest>(string input, Type type, IFormatProvider formatProvider)
        where TDest: struct, Enum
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
            bool isDefined = Enum.IsDefined(val);
        #else
            object val = Enum.Parse(type, input, ignoreCase: true);
            bool isDefined = Enum.IsDefined(type, val);
        #endif

        if (!isDefined)
        {
            throw new Exception($"{type.Name} value {val} not valid.");
        }

        return (TDest)val;
    }

    private static TDest CastNoBox<TValue, TDest>(TValue value)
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