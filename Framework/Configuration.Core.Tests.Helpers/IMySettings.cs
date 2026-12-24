namespace JJ.Framework.Configuration.Core.Tests.Helpers;

public interface IMySettings
{
    int MySetting { get; }
    bool MyBool { get; }
    decimal MyDecimal { get; }
    int? MyNull { get; }
    TimeSpan MyTimeSpan { get; }
}