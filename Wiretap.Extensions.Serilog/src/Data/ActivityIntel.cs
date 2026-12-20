using System;
using Serilog.Events;
using Wiretap.Data;
using Wiretap.Extensions.Serilog.Core;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Groups completed activity durations by event for the specified logger and activity.</summary>
public sealed class ActivityIntel(string loggerName, string activityName) : Intel, IObserver<LogEvent>
{
    public void OnNext(LogEvent logEvent)
    {
        if (logEvent.ScalarEquals(("SourceContext", loggerName)) &&
            logEvent.ScalarEquals(("activity.about", activityName)) &&
            logEvent.ScalarEquals(ActivityStatus.Ended))
        {
            // Custom ended events must supply the same label and duration as the predefined outcomes.
            var label = logEvent.Scalar<string>(ActivityEvent.Name);
            var durationMs = logEvent.Scalar<long>(ActivityTiming.DurationMs.Name);
            CountItem(label, durationMs);
        }
    }

    public void OnCompleted() { }

    public void OnError(Exception error) { }
}
