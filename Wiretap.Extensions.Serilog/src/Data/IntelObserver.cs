using System;
using Serilog.Events;
using Wiretap.Data;
using Wiretap.Extensions.Serilog.Core;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Filters log events by logger and activity name. Duration collection is pending.</summary>
public sealed class IntelObserver(string loggerName, string activityName) : Intel, IObserver<LogEvent>
{
    public void OnNext(LogEvent logEvent)
    {
        if (!logEvent.ScalarEquals(("SourceContext", loggerName)) ||
            !logEvent.ScalarEquals(("activity.about", activityName)))
        {
            return;
        }

        // TODO: Enable once ended activities carry their outcome and duration automatically.
        /*
        if (logEvent.ScalarEquals(ActivityStatus.Ended))
        {
            var label = logEvent.Scalar<string>(ActivityEvent.Name);
            var durationMs = logEvent.Scalar<long>(ActivityDurationMs.Name);
            CountItem(label, durationMs);
        }
        */
    }

    public void OnCompleted() { }

    public void OnError(Exception error) { }
}
