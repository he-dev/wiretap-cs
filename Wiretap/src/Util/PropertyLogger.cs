using System;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Wiretap.Util;

public class PropertyLogger(ILogger logger, params (string Name, object? Value)[] properties) : ILogger
{
    /// <summary>Creates a new <see cref="PropertyLogger"/> by merging properties.</summary>
    public PropertyLogger Properties(params (string Name, object? Value)[] pairs)
    {
        return new PropertyLogger(logger, [.. properties, .. pairs]);
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return logger.BeginScope(state);
    }

    public bool IsEnabled(LogLevel logLevel) => logger.IsEnabled(logLevel);

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        var latest =
            properties
                .GroupBy(p => p.Name)
                .Select(group => group.Last())
                .ToDictionary();

        using var scope = latest.Count > 0 ? logger.BeginScope(latest) : null;

        if (IsEnabled(logLevel))
        {
            logger.Log(logLevel, eventId, state, exception, formatter);
        }
    }
}