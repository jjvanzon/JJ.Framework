namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converterextensions" />
public static class ConverterExtensions
{
    /// <inheritdoc cref="_convert" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? Convert<TDest>(this object? source)
        => Converter.Convert<TDest>(source);

    /// <inheritdoc cref="_convert" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? Convert<TDest>(this string? source)
        => Converter.Convert<TDest>(source);
}
