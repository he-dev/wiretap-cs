using System.Collections.Immutable;

namespace Wiretap.Data;

/// <summary>Identifies what happened during an activity.</summary>
/// <remarks>
/// When an event array is passed as a message argument, its first property determines
/// which placeholder it can fill. Keep <c>activity.event</c> first. The entire array
/// enters the log scope so status and timing are available to other placeholders and observers.
/// </remarks>
public readonly record struct ActivityEvent(string Value) : ILogEventProperty
{
    public const string Name = "activity.event";

    public static readonly ImmutableArray<LogEventProperty> Init = [new ActivityEvent("init"), ActivityTiming.ElapsedMs];

    /// <summary>Reports progress without ending the activity.</summary>
    public static readonly ImmutableArray<LogEventProperty> Tick = [new ActivityEvent("tick"), ActivityTiming.ElapsedMs];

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