using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Wiretap.Core.Scopes;

public sealed class ActivityScope(ILogger logger, Activity activity, IDisposable? loggerScope) : ILogger, IDisposable
{
    private IDisposable? LoggerScope { get; } = loggerScope;

    private Stopwatch Stopwatch => Stopwatch.StartNew();

    internal Activity Activity { get; } = activity;

    public TimeSpan Elapsed => Stopwatch.Elapsed;

    public static ActivityScope About
    (
        ILogger logger,
        string about,
        (string Name, object? Value)[]? properties = null,
        Action<Activity>? configure = null
    )
    {
        var activity = new Activity(about);
        configure?.Invoke(activity);
        activity.Start();

        var scope = logger.BeginScopeWith([("activity.about", about), .. properties ?? []]);
        return new ActivityScope(logger, activity, scope);
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return logger.BeginScope(state);
    }

    public bool IsEnabled(LogLevel logLevel) => logger.IsEnabled(logLevel);

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (IsEnabled(logLevel))
        {
            var parentId = Activity.ParentSpanId == default ? null : Activity.ParentSpanId.ToHexString();
            using var traceScope = logger.BeginScopeWith
            (
                ("trace.id", Activity.TraceId.ToHexString()),
                ("trace.span_id", Activity.SpanId.ToHexString()),
                ("trace.parent_id", parentId)
            );

            logger.Log(logLevel, eventId, state, exception, formatter);
        }
    }

    public void Dispose()
    {
        Activity.Dispose();
        LoggerScope?.Dispose();
    }
}