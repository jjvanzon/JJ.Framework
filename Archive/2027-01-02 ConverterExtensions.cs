namespace JJ.Framework.Conversion.Core.Obsolete;

/// <inheritdoc cref="_converterextensions" />
public static class ConverterExtensions
{
    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source)
        => Converter.To<TDest>(source);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, IFormatProvider formatProvider)
        => Converter.To<TDest>(source, formatProvider);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, NumberStyles numberStyles)
        => Converter.To<TDest>(source, numberStyles);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static TDest? To<TDest>(this object? source, IFormatProvider formatProvider, NumberStyles numberStyles)
        => Converter.To<TDest>(source, formatProvider, numberStyles);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType)
        => Converter.To(source, destType);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, IFormatProvider formatProvider)
        => Converter.To(source, destType, formatProvider);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, NumberStyles numberStyles)
        => Converter.To(source, destType, numberStyles);

    /// <inheritdoc cref="_to" />
    [return: NotNullIfNotNull(nameof(source))]
    public static object? To(this object? source, Type destType, IFormatProvider formatProvider, NumberStyles numberStyles)
        => Converter.To(source, destType, formatProvider, numberStyles);
}
