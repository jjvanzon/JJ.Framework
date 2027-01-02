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
        => To<TDest?>(source, GetCurrentCulture());
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, IFormatProvider formatProvider)
        => To<TDest?>(source, formatProvider, Any);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, NumberStyles numberStyles)
        => To<TDest>(source, GetCurrentCulture(), numberStyles);
    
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

        Type? underlyingType = Nullable.GetUnderlyingType(typeof(TDest));
        if (underlyingType != null)
        {
            if (IsNullOrWhiteSpace(input))
                return default;

            // Parse non-generic with box/unbox for nullable underlying types.
            return (TDest?)Converter.Parse(input, underlyingType, formatProvider, numberStyles);
        }

        if (typeof(TDest).IsEnum)
            return (TDest)ParseEnum(input, typeof(TDest), formatProvider);

        if (typeof(TDest) == typeof(Guid))
            return CastNoBox<Guid, TDest>(ConverterUtil.ParseGuid(input));

        if (typeof(TDest) == typeof(DateTime))
            return CastNoBox<DateTime, TDest>(DateTime.Parse(input, formatProvider));

        if (typeof(TDest) == typeof(DateTimeOffset))
            return CastNoBox<DateTimeOffset, TDest>(DateTimeOffset.Parse(input, formatProvider));

        input = RemoveWhiteSpace(input);

        if (typeof(TDest) == typeof(byte))
            return CastNoBox<byte, TDest>(byte.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(sbyte))
            return CastNoBox<sbyte, TDest>(sbyte.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(short))
            return CastNoBox<short, TDest>(short.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(ushort))
            return CastNoBox<ushort, TDest>(ushort.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(int))
            return CastNoBox<int, TDest>(int.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(uint))
            return CastNoBox<uint, TDest>(uint.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(long))
            return CastNoBox<long, TDest>(long.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(ulong))
            return CastNoBox<ulong, TDest>(ulong.Parse(input, numberStyles, formatProvider));

        #if NET7_0_OR_GREATER

        if (typeof(TDest) == typeof(Int128))
            return CastNoBox<Int128, TDest>(Int128.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(UInt128))
            return CastNoBox<UInt128, TDest>(UInt128.Parse(input, numberStyles, formatProvider));

        #endif

        #if NET5_0_OR_GREATER

        if (typeof(TDest) == typeof(Half))
            return CastNoBox<Half, TDest>(Half.Parse(input, formatProvider));

        #endif

        if (typeof(TDest) == typeof(float))
            return CastNoBox<float, TDest>(float.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(double))
            return CastNoBox<double, TDest>(double.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(decimal))
            return CastNoBox<decimal, TDest>(decimal.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(TimeSpan))
            return CastNoBox<TimeSpan, TDest>(TimeSpan.Parse(input, formatProvider));

        #if NET6_0_OR_GREATER

        if (typeof(TDest) == typeof(DateOnly))
            return CastNoBox<DateOnly, TDest>(DateOnly.Parse(input, formatProvider));

        if (typeof(TDest) == typeof(TimeOnly))
            return CastNoBox<TimeOnly, TDest>(TimeOnly.Parse(input, formatProvider));

        #endif

        // TODO: Review this char-based code. System.Convert will box either way.
        // You have to return the first char if it exists.
        if (typeof(TDest) == typeof(char))
            return CastNoBox<char, TDest>(Convert.ToChar(input, formatProvider));

        if (typeof(TDest) == typeof(bool))
            return CastNoBox<bool, TDest>(bool.Parse(input));

        if (typeof(TDest) == typeof(IntPtr))
        {
            long number = long.Parse(input, numberStyles, formatProvider);
            return CastNoBox<IntPtr, TDest>(new IntPtr(number));
        }

        if (typeof(TDest) == typeof(UIntPtr))
        {
            ulong number = ulong.Parse(input, numberStyles, formatProvider);
            return CastNoBox<UIntPtr, TDest>(new UIntPtr(number));
        }

        return (TDest)Convert.ChangeType(input, typeof(TDest), formatProvider);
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