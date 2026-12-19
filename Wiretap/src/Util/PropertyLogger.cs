using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Wiretap.Core;
using Wiretap.Data;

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
        if (!IsEnabled(logLevel))
        {
            return;
        }

        using var scope = properties.Length > 0 ? logger.BeginScopeWith(properties) : null;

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
                    if (ReferenceEquals(value, Wired.Auto))
                    {
                        value = PropertyScope.Current?.TryGetValue(name, out var resolved) == true
                            ? resolved
                            : $"{{auto:{name}?}}";
                    }

                    arguments[i] = value;
                }

                logger.Log(logLevel, eventId, exception, template, arguments);
                return;
            }
        }

        logger.Log(logLevel, eventId, state, exception, formatter);
    }
}
