// ReSharper disable UseSymbolAlias
#pragma warning disable IDE0002 // Static qualifier

namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static class Converter
{
    // TODO: Types as parameters
    // TODO: <T1, T2> variant.
    // TODO: Non-nullable variants somehow
    // TODO: Struct variants somehow

    private static readonly IFormatProvider _defaultFormatProvider = CultureInfo.GetCultureInfo("en-US");

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(object? source)
        => To<TDest>(source, _defaultFormatProvider);
    
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(object? source, IFormatProvider formatProvider)
    {
        Type destType = typeof(TDest);

        try
        {
            // Convert null to null
            if (source == null) 
            {
                // TODO: Does not work between structs and reference types e.g. object? => short?
                return (TDest?)(object?)null;
            }

            // Convert to base or interface
            if (source is TDest dest)
            {
                return dest;
            }

            // Parse
            if (source is string str)
            {
                return (TDest)Converter.Parse(str, destType, formatProvider)!;
            }

            // Convert to object
            if (destType == typeof(object))
            {
                return (TDest)source;
            }

            // Use IConvertible
            if (source is IConvertible)
            {
                return (TDest)Convert.ChangeType(source, destType);
            }

            // No more options
            throw new Exception("Conversion not possible.");
        }
        catch (Exception ex)
        {
            Type sourceType = typeof(object);
           
            if (source != null)
            {
                sourceType = source.GetType();
            }
                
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

        #if NET7_0_OR_GREATER
        if (type == typeof(Int128))
        {
           return Int128.Parse(input, formatProvider);
        }
        #endif

        if (type == typeof(IntPtr))
        {
            int number = Int32.Parse(input);
            return new IntPtr(number);
        }

        if (type == typeof(UIntPtr))
        {
            uint number = UInt32.Parse(input);
            return new UIntPtr(number);
        }

        return Convert.ChangeType(input, type, formatProvider);
    }
}