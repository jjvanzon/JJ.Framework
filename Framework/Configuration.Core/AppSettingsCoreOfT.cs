namespace JJ.Framework.Configuration.Core;

/// <inheritdoc cref="_appsettingscoreoft" />
public static class AppSettingsCore<TInterface>
{
    /// <inheritdoc cref="_get" />
    public static TValue Get<TValue>(Expression<Func<TInterface, TValue>> expression)
    {
        string name = ExpressionHelper.GetName(expression);
        string text = AppSettingsCore.Get(name);
        TValue value = text.To<TValue>();
        return value;
    }
}