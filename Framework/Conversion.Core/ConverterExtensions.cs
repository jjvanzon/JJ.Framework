namespace JJ.Framework.Conversion.Core;

/// <inheritdoc cref="_converterextensions" />
public static class ConverterExtensions
{
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source)
        where TDest : notnull
        => Converter.To<TDest>(source);
}
