namespace Wiretap.Data;

public record ActivityEvent(object? Value)
{
    public const string Name = "activity.event";

    public static ActivityEvent Is(string about) => new ActivityEvent(about);

    public static readonly ActivityEvent First = new ActivityEvent(nameof(First));
    public static readonly ActivityEvent Last = new ActivityEvent(nameof(Last));
    public static readonly ActivityEvent Beep = new ActivityEvent(nameof(Beep));
    public static readonly ActivityEvent Tick = new ActivityEvent(nameof(Tick));

    public static implicit operator (string Name, object? Value)(ActivityEvent activityEvent) => (Name, activityEvent.Value);
}