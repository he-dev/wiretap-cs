namespace Wiretap.Data;

public record ActivityEvent(object? Value)
{
    public const string Name = "activity.event";

    public static ActivityEvent Is(string about) => new ActivityEvent(about);


    /// <summary>Marks the first event of an activity scope as <c>activity.about</c>.</summary>
    public static readonly ActivityEvent First = new ActivityEvent(nameof(First));

    /// <summary>Marks the last event of an activity scope as <c>activity.about</c>.</summary>
    public static readonly ActivityEvent Last = new ActivityEvent(nameof(Last));

    /// <summary>No idea what this might be good for, but it's a cool name.</summary>
    public static readonly ActivityEvent Beep = new ActivityEvent(nameof(Beep));

    public static readonly ActivityEvent Tick = new ActivityEvent(nameof(Tick));

    public static implicit operator (string Name, object? Value)(ActivityEvent activityEvent) => (Name, activityEvent.Value);
}