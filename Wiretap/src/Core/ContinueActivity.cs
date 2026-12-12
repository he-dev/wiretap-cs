using System;
using System.Diagnostics;

namespace Wiretap.Core;

public static class ContinueActivity
{
    public static Activity About(string about, string traceId, string? parentId = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(about);
        ArgumentException.ThrowIfNullOrEmpty(traceId);

        var activity = new Activity(about);
        var parsedTraceId = ActivityTraceId.CreateFromString(traceId.AsSpan());
        var parsedParentId = parentId is null ? default : ActivitySpanId.CreateFromString(parentId.AsSpan());

        // core: Explicit incoming context takes precedence over Activity.Current.
        activity.SetIdFormat(ActivityIdFormat.W3C);
        activity.SetParentId(parsedTraceId, parsedParentId);
        activity.Start();

        return activity;
    }
}