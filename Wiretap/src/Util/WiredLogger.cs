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

        // core: We have received some args like: .LogInformation("Hello {where}!", "world")
        if (state is IReadOnlyList<KeyValuePair<string, object?>> fields)
        {
            // ReSharper disable once MergeIntoLogicalPattern - keep them separate; too many lengthy conditions for one IF.
            // note: Microsoft appends the original template after the named arguments.
            if (fields is [_, .., { Key: "{OriginalFormat}", Value: string template }])
            {
                // A later argument can supply properties for an earlier Wired.FromScope.
                // Collect the entire event before resolving any references.
                var allProperties = properties;
                var args = new object?[fields.Count - 1];
                for (var i = 0; i < args.Length; i++)
                {
                    var (argName, argValue) = fields[i];

                    switch (argValue)
                    {
                        case ImmutableArray<LogEventProperty> argProperties:
                            if (argProperties.IsDefaultOrEmpty)
                            {
                                argValue = $"{{{argName}[{i}]: empty-collection}}";
                                break;
                            }

                            // core: If there are currently no other properties, reuse the current arg's array.
                            allProperties = allProperties.IsEmpty ? argProperties : allProperties.AddRange(argProperties);
                            argValue = argProperties[0].Name == argName
                                ? Wired.FromScope
                                : $"{{{argName}[{i}]: does-not-match-arg={argProperties[0].Name}}}";
                            break;

                        case ILogEventProperty property:
                            argValue = property.Name == argName
                                ? property.Value
                                : $"{{{argName}[{i}]: does-not-match-arg={property.Name}}}";
                            break;
                    }

                    args[i] = argValue;
                }

                // The second pass reuses the timing captured for the event so the message
                // and the structured properties always report the same duration.
                using var scope = allProperties.IsEmpty ? null : logger.BeginScopeWith(allProperties.AsSpan());
                for (var i = 0; i < args.Length; i++)
                {
                    if (args[i] is Wired.ScopeReference)
                    {
                        var name = fields[i].Key;
                        args[i] = PropertyScope.Current?.TryGetValue(name, out var resolved) == true
                            ? resolved
                            : $"{{{name}[{i}]: not-in-scope}}";
                    }
                }

                logger.Log(logLevel, eventId, exception, template, args);
                return;
            }
        }

        using var loggerScope = properties.IsEmpty ? null : logger.BeginScopeWith(properties.AsSpan());
        logger.Log(logLevel, eventId, state, exception, formatter);
    }
}