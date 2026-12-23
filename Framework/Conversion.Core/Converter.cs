// ReSharper disable UseSymbolAlias
namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converter" />
public static class Converter
{
    // TODO: Types as parameters
    // TODO: <T1, T2> variant.
    // TODO: With IFormatProvider
    // TODO: Non-nullable variants somehow
    // TODO: Struct variants somehow

    /// <inheritdoc cref="_convert" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? Convert<TDest>(object? source)
    {
        try
        {
            // Convert null to null
            if (source == null) 
            {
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
                return Convert<TDest>(str);
            }

            Type destType = typeof(TDest);

            // Convert to object
            if (destType == typeof(object))
            {
                return (TDest)source;
            }

            // Use IConvertible
            if (source is IConvertible)
            {
                return (TDest)System.Convert.ChangeType(source, destType);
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
                $"Value could not be converted from {sourceType.FullName} to {typeof(TDest).FullName}.", ex);
        }
    }

    /// <inheritdoc cref="_convert" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? Convert<TDest>(string? source)
        where TDest : struct
    {
        if (source == null) 
        {
            return null;
        }

        Type destType = typeof(TDest);

        // Enums
        if (destType.IsSubclassOf(typeof(Enum))) // TODO: Isn't there an IsEnum property we can use?
        {
            return (TDest)Enum.Parse(destType, source);
        }

        // TODO: Nullable types, other specifics.
 
        return (TDest)System.Convert.ChangeType(source, destType);
    }


}