using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.Extensions.Logging;
using Wiretap.Core;
using Wiretap.Data;

namespace Wiretap.Util;

public class WiredLogger(ILogger logger, params ImmutableArray<LogEventProperty> properties) : ILogger
{
    /// <summary>Creates a new <see cref="WiredLogger"/> by merging properties.</summary>
    public WiredLogger Properties(params ReadOnlySpan<LogEventProperty> pairs)
    {
        return new WiredLogger(logger, properties.AddRange(pairs));
    }

    /// <summary>Reuses predefined event properties when the logger has no properties of its own.</summary>
    public WiredLogger Properties(ImmutableArray<LogEventProperty> pairs)
    {
        return new WiredLogger(logger, properties.IsEmpty ? pairs : properties.AddRange(pairs));
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return logger.BeginScope(state);
    }

    public bool IsEnabled(LogLevel logLevel) => logger.IsEnabled(logLevel);

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        // Push the event properties first so Wired.FromScope in the message reuses the
        // duration captured for the event instead of reading the stopwatch again.
        using var scope = properties.Length > 0 ? logger.BeginScopeWith(properties.AsSpan()) : null;

        if (state is IReadOnlyList<KeyValuePair<string, object?>> fields)
        {
            // ReSharper disable once MergeIntoLogicalPattern - keep them separate; too many lengthy conditions for one IF.
            // Microsoft appends the original template after the named arguments.
            if (fields is [_, .., { Key: "{OriginalFormat}", Value: string template }])
            {
                var arguments = new object?[fields.Count - 1];
                for (var i = 0; i < arguments.Length; i++)
                {
                    var (name, value) = fields[i];
                    arguments[i] = value switch
                    {
                        ILogEventProperty property when property.Name != name =>
                            $"{{{name}: does-not-match-argument={property.Name}}}",

                        // Timing properties carry the same marker as a direct Wired.FromScope argument.
                        Wired.ScopeReference or ILogEventProperty { Value: Wired.ScopeReference } =>
                            PropertyScope.Current?.TryGetValue(name, out var resolved) == true
                                ? resolved
                                : $"{{{name}: not-in-scope}}",

                        ILogEventProperty property => property.Value,

                        _ => value
                    };
                }

                logger.Log(logLevel, eventId, exception, template, arguments);
                return;
            }
        }

        logger.Log(logLevel, eventId, state, exception, formatter);
    }
}
