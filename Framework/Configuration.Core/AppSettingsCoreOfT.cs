namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettingscoreoft" />
public static class AppSettingsCore<TInterface>
{
    /// <inheritdoc cref="_get" />
    public static TValue Get<TValue>(Expression<Func<TInterface, TValue>> expression)
    {
        string name = ExpressionHelper.GetName(expression);
        string stringValue = AppSettingsCore.Get(name);
        TValue value = ConvertValue<TValue>(stringValue);
        return value;
    }

    private static TValue ConvertValue<TValue>(object input)
    {
        // TODO: Make a decent port of a conversion helper. Call it Conversion.Core? Make it more flexible?
        //return ConversionHelper.ConvertValue<TValue>(stringValue);
        return (TValue)Convert.ChangeType(input, typeof(TValue));
    }
}