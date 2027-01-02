// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Use short static

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static partial class Converter
{
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source)
        => To<TDest?>(source, GetCurrentCulture(), Any);
    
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
        // Convert null to null
        if (source == null) 
            return default; // TODO: Does not work between structs and reference types e.g. object? => short?
            
        // Convert to object
        if (typeof(TDest) == typeof(object))
            return (TDest)source;

        // Convert to base or interface
        if (source is TDest dest)
            return dest;

        // Parse
        if (source is string str)
            return Parse_WithNullable<TDest>(str, formatProvider, numberStyles)!;

        // Use IConvertible
        if (source is IConvertible)
            return (TDest)Convert.ChangeType(source, typeof(TDest), formatProvider);

        throw new Exception($"Value could not be converted from {source.GetType().FullName} to {typeof(TDest).FullName}.");
    }

    private static TDest? Parse_WithNullable<TDest>(string input, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        bool isNullable = typeof(TDest).IsValueType && default(TDest) is null;
        if (isNullable)
        {
            if (IsNullOrWhiteSpace(input))
                return default;

            // Parse non-generic
            Type underlying = Nullable.GetUnderlyingType(typeof(TDest)).NotNull();
            return (TDest)Parse_NonNullable(input, underlying, formatProvider, numberStyles); 
        }

        return Parse_NonNullable<TDest>(input, formatProvider, numberStyles);
    }

    private static TDest Parse_NonNullable<TDest>(string input, IFormatProvider formatProvider, NumberStyles numberStyles)
    {
        ThrowIfNull(formatProvider);

        if (typeof(TDest).IsEnum)
            return (TDest)ParseEnum(input, typeof(TDest), formatProvider);

        if (typeof(TDest) == typeof(Guid))
            return (TDest)(object)(ConverterUtil.ParseGuid(input));

        if (typeof(TDest) == typeof(DateTime))
            return (TDest)(object)(DateTime.Parse(input, formatProvider));

        if (typeof(TDest) == typeof(DateTimeOffset))
            return (TDest)(object)(DateTimeOffset.Parse(input, formatProvider));

        input = RemoveWhiteSpace(input);

        if (typeof(TDest) == typeof(byte))
            return (TDest)(object)(byte.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(sbyte))
            return (TDest)(object)(sbyte.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(short))
            return (TDest)(object)(short.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(ushort))
            return (TDest)(object)(ushort.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(int))
            return (TDest)(object)(int.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(uint))
            return (TDest)(object)(uint.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(long))
            return (TDest)(object)(long.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(ulong))
            return (TDest)(object)(ulong.Parse(input, numberStyles, formatProvider));

        #if NET7_0_OR_GREATER

        if (typeof(TDest) == typeof(Int128))
            return (TDest)(object)(Int128.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(UInt128))
            return (TDest)(object)(UInt128.Parse(input, numberStyles, formatProvider));

        #endif

        #if NET5_0_OR_GREATER

        if (typeof(TDest) == typeof(Half))
            return (TDest)(object)(Half.Parse(input, formatProvider));

        #endif

        if (typeof(TDest) == typeof(float))
            return (TDest)(object)(float.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(double))
            return (TDest)(object)(double.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(decimal))
            return (TDest)(object)(decimal.Parse(input, numberStyles, formatProvider));

        if (typeof(TDest) == typeof(TimeSpan))
            return (TDest)(object)(TimeSpan.Parse(input, formatProvider));

        #if NET6_0_OR_GREATER

        if (typeof(TDest) == typeof(DateOnly))
            return (TDest)(object)(DateOnly.Parse(input, formatProvider));

        if (typeof(TDest) == typeof(TimeOnly))
            return (TDest)(object)(TimeOnly.Parse(input, formatProvider));

        #endif

        if (typeof(TDest) == typeof(bool))
            return (TDest)(object)(bool.Parse(input));

        if (typeof(TDest) == typeof(IntPtr))
        {
            long number = long.Parse(input, numberStyles, formatProvider);
            return (TDest)(object)(new IntPtr(number));
        }

        if (typeof(TDest) == typeof(UIntPtr))
        {
            ulong number = ulong.Parse(input, numberStyles, formatProvider);
            return (TDest)(object)(new UIntPtr(number));
        }

        return (TDest)Convert.ChangeType(input, typeof(TDest), formatProvider);
    }

    #pragma warning disable IDE0051 // Unused private member
    private static TDest ParseEnumGeneric<TDest>(string input, Type type, IFormatProvider formatProvider)
    #pragma warning restore IDE0051
        where TDest: struct, Enum
    {
        #if !NET6_0_OR_GREATER
            return (TDest)ParseEnum(input, type, formatProvider);
        #else

            input = StripNumForEnum(input, formatProvider);

            TDest val = Enum.Parse<TDest>(input, ignoreCase: true);
            if (!Enum.IsDefined(val))
            {
                throw new Exception($"{type.Name} value {val} not valid.");
            }

            return val;

        #endif
    }
}