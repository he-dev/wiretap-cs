namespace Wiretap.Data;

public readonly record struct ActivityStatus(string Value) : ILogEventProperty
{
    public const string Name = "activity.status";

    public static readonly ActivityStatus Ended = new("ended");

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static implicit operator LogEventProperty(ActivityStatus status)
    {
        return new LogEventProperty(Name, status.Value);
    }
}
