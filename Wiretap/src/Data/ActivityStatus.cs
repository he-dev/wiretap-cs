namespace Wiretap.Data;

public record ActivityStatus(string Value)
{
    public const string Name = "activity.status";

    public static readonly ActivityStatus Ended = new("ended");

    public static implicit operator LogEventProperty(ActivityStatus status)
    {
        return new LogEventProperty(Name, status.Value);
    }
}
