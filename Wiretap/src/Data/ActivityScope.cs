using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Wiretap.Data;

/// <summary>Measures an activity independently of the lifetime of a borrowed tracing activity.</summary>
/// <param name="properties">Includes the activity name under <c>activity.about</c> and its trace identifiers.</param>
/// <param name="scope">The underlying logging scope.</param>
/// <param name="activity">The activity to dispose with this scope. Omit for borrowed activities.</param>
public sealed class ActivityScope(
    IReadOnlyDictionary<string, object?> properties,
    IDisposable? scope,
    Activity? activity = null
) : PropertyScope(properties, scope)
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    public new static ActivityScope? Current => PropertyScope.Current?.OfType<ActivityScope>().FirstOrDefault();

    public string About { get; } = (string)properties["activity.about"]!;

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public long ElapsedMs => _stopwatch.ElapsedMilliseconds;

    internal static ActivityScope Push(ILogger logger, string about, ReadOnlySpan<LogEventProperty> properties)
    {
        ArgumentException.ThrowIfNullOrEmpty(about);

        var activity = new Activity(about).Start();
        try
        {
            var values = Properties(activity, properties);
            return Push(new ActivityScope(values, logger.BeginScope(values), activity));
        }
        catch
        {
            // meta: If scope creation fails, the caller never receives a scope to dispose.
            activity.Dispose();
            throw;
        }
    }

    internal static ActivityScope Push(ILogger logger, Activity activity, ReadOnlySpan<LogEventProperty> properties)
    {
        ArgumentNullException.ThrowIfNull(activity);

        if (activity.Id is null)
        {
            throw new ArgumentException("Activity has not been started.", nameof(activity));
        }

        if (activity.IsStopped)
        {
            throw new ArgumentException("Activity has already stopped.", nameof(activity));
        }

        var values = Properties(activity, properties);
        return Push(new ActivityScope(values, logger.BeginScope(values)));
    }

    private static Dictionary<string, object?> Properties(Activity activity, ReadOnlySpan<LogEventProperty> properties)
    {
        var values = new Dictionary<string, object?>(properties.Length + 4);
        foreach (var (name, value) in properties)
        {
            values.Add(name, value);
        }

        values.Add("activity.about", activity.OperationName);
        values.Add("trace.id", activity.TraceId.ToHexString());
        values.Add("trace.span_id", activity.SpanId.ToHexString());
        values.Add("trace.parent_id", activity.ParentSpanId == default ? null : activity.ParentSpanId.ToHexString());

        return values;
    }

    public override bool TryGetValue(string name, out object? value)
    {
        if (name == ActivityTiming.ElapsedMs.Name || name == ActivityTiming.DurationMs.Name)
        {
            value = ElapsedMs;
            return true;
        }

        return base.TryGetValue(name, out value);
    }

    protected override void OnDispose()
    {
        _stopwatch.Stop();
        activity?.Dispose();
    }
}
