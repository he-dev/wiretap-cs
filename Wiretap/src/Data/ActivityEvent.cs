using System.Collections.Immutable;

namespace Wiretap.Data;

public record ActivityEvent(string Value) : ILogEventProperty
{
    public const string Name = "activity.event";

    public static readonly ImmutableArray<LogEventProperty> Init =
        [new ActivityEvent("init"), ActivityTiming.ElapsedMs];

    /// <summary>Reports progress without ending the activity.</summary>
    public static readonly ImmutableArray<LogEventProperty> Tick =
        [new ActivityEvent("tick"), ActivityTiming.ElapsedMs];

    // ActivityIntel groups completed activities by event and measures their duration.
    public static readonly ImmutableArray<LogEventProperty> Veto = [new ActivityEvent("veto"), ActivityStatus.Ended, ActivityTiming.DurationMs];

    public static readonly ImmutableArray<LogEventProperty> Halt = [new ActivityEvent("halt"), ActivityStatus.Ended, ActivityTiming.DurationMs];

    public static readonly ImmutableArray<LogEventProperty> Fail = [new ActivityEvent("fail"), ActivityStatus.Ended, ActivityTiming.DurationMs];

    public static readonly ImmutableArray<LogEventProperty> Okay = [new ActivityEvent("okay"), ActivityStatus.Ended, ActivityTiming.DurationMs];

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static implicit operator LogEventProperty(ActivityEvent activityEvent)
    {
        return new LogEventProperty(Name, activityEvent.Value);
    }
}
