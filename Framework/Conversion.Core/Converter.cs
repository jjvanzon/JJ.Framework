// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Static qualifier

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static class Converter
{
    // TODO: <T1, T2> variant.
    // TODO: Non-nullable variants somehow
    // TODO: Struct variants somehow

    private static readonly IFormatProvider _defaultFormatProvider = CultureInfo.GetCultureInfo("en-US");

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(object? source)
        => (TDest?)To(source, typeof(TDest), _defaultFormatProvider);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(object? source, Type destType)
        => To(source, destType, _defaultFormatProvider);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(object? source, IFormatProvider formatProvider)
        => (TDest?)To(source, typeof(TDest), formatProvider);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(object? source, Type destType, IFormatProvider formatProvider)
    {
        ThrowIfNull(destType);

        Type? sourceType = null;

        try
        {
            // Convert null to null
            if (source == null) 
            {
                // TODO: Does not work between structs and reference types e.g. object? => short?
                return null;
            }
            
            // Convert to object
            if (destType == typeof(object))
            {
                return source;
            }

            sourceType = source.GetType();

            // Convert to base or interface
            if (destType.IsAssignableFrom(sourceType))
            {
                return source;
            }

            // Parse
            if (source is string str)
            {
                return Converter.Parse(str, destType, formatProvider)!;
            }

            // Use IConvertible
            if (source is IConvertible)
            {
                return Convert.ChangeType(source, destType, formatProvider);
            }

            // No more options
            throw new Exception("Conversion not possible.");
        }
        catch (Exception ex)
        {
            sourceType ??= typeof(object);
                
            throw new Exception(
                $"Value could not be converted from {sourceType.FullName} to {destType.FullName}.", ex);
        }
    }

    private static object? Parse(string input, Type type, IFormatProvider formatProvider)
    {
        ThrowIfNull(formatProvider);

        Type? underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
        {
            if (IsNullOrWhiteSpace(input))
            {
                return null;
            }
            type = underlying;
        }

        if (type.IsEnum)
        {
            return Enum.Parse(type, input);
        }

        if (type == typeof(TimeSpan))
        {
            return TimeSpan.Parse(input, formatProvider);
        }

        if (type == typeof(Guid))
        {
            return new Guid(input);
        }

        #if NET5_0_OR_GREATER

        if (type == typeof(Half))
        {
           return Half.Parse(input, formatProvider);
        }

        #endif

        #if NET7_0_OR_GREATER

        if (type == typeof(Int128))
        {
           return Int128.Parse(input, formatProvider);
        }

        if (type == typeof(UInt128))
        {
           return UInt128.Parse(input, formatProvider);
        }

        #endif

        if (type == typeof(IntPtr))
        {
            int number = int.Parse(input);
            return new IntPtr(number);
        }

        if (type == typeof(UIntPtr))
        {
            uint number = uint.Parse(input);
            return new UIntPtr(number);
        }

        return Convert.ChangeType(input, type, formatProvider);
    }
}