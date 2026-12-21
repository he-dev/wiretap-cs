namespace Wiretap.Data;

public readonly record struct LogEventProperty(string Name, object? Value) : ILogEventProperty
{
    public static implicit operator LogEventProperty((string Name, object? Value) property)
    {
        return new LogEventProperty(property.Name, property.Value);
    }
}
