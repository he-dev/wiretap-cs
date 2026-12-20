namespace Wiretap.Data;

/// <summary>Defers reading the activity clock until the event is logged.</summary>
public static class ActivityTiming
{
    public static readonly LogEventProperty ElapsedMs = new("activity.elapsed_ms", Wired.FromScope);
    public static readonly LogEventProperty DurationMs = new("activity.duration_ms", Wired.FromScope);
}
