using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;
using Wiretap.Data;

namespace Wiretap.Extensions.Serilog.Core;

public static class LogEventExtensions
{
    extension(LogEvent logEvent)
    {
        public bool LoggerIs<TLoggerName>()
        {
            // note: There is no need to ensure this property exists. It's a built-in one.
            return
                logEvent.Properties.TryGetValue("SourceContext", out var value)
                && value is ScalarValue { Value: string name }
                && StringComparer.OrdinalIgnoreCase.Equals(name, typeof(TLoggerName).FullName);
        }

        public bool ScalarExists(string name)
        {
            return
                logEvent.Properties.TryGetValue(name, out var property)
                && property is ScalarValue;
        }

        public bool ScalarMatches<T>(string name, Func<T, bool> predicate)
        {
            if (!logEvent.Properties.TryGetValue(name, out var property))
            {
                return false;
            }

            // core: Wrong type is an unacceptable mistake so throw, otherwise it goes unnoticed.
            if (property is not ScalarValue { Value: T scalar })
            {
                throw new InvalidOperationException($"Log event property '{name}' is a {property.GetType().Name}. Expected a sequence.");
            }

            return predicate(scalar);
        }

        public bool ScalarEquals((string Name, object? Value) property)
        {
            if (!logEvent.Properties.TryGetValue(property.Name, out var other))
            {
                return false;
            }

            // core: Wrong type is an unacceptable mistake so throw, otherwise it goes unnoticed.
            if (other is not ScalarValue scalar)
            {
                throw new InvalidOperationException($"Log event property '{property.Name}' is a {property.GetType().Name}. Expected a sequence.");
            }

            return object.Equals(scalar.Value, property.Value);
        }

        [return: NotNullIfNotNull("defaultValue")]
        public T? ScalarOrDefault<T>(string name, T? defaultValue = default)
        {
            if (!logEvent.Properties.TryGetValue(name, out var property))
            {
                return defaultValue;
            }

            // core: Wrong type is an unacceptable mistake so throw, otherwise it goes unnoticed.
            if (property is not ScalarValue { Value: T scalar })
            {
                throw new InvalidOperationException($"Log event property '{name}' is a {property.GetType().Name}. Expected a sequence.");
            }

            return scalar;
        }

        public T Scalar<T>(string name)
        {
            if (!logEvent.Properties.TryGetValue(name, out var property))
            {
                throw new KeyNotFoundException($"Log event has no property named '{name}'.");
            }

            if (property is not ScalarValue { Value: T scalar })
            {
                throw new InvalidOperationException($"Log event property '{name}' is a {property.GetType().Name}. Expected a sequence.");
            }

            return scalar;
        }

        public IEnumerable<T> Sequence<T>(string name)
        {
            if (!logEvent.Properties.TryGetValue(name, out var property))
            {
                throw new KeyNotFoundException($"Log event has no property named '{name}'.");
            }

            if (property is not SequenceValue sequence)
            {
                throw new InvalidOperationException($"Log event property '{name}' is a {property.GetType().Name}. Expected a sequence.");
            }

            return sequence.Elements.Select((element, index) =>
            {
                if (element is not ScalarValue scalar)
                {
                    throw new InvalidCastException($"Sequence '{name}' has a {element.GetType().Name} at index {index}. Expected a scalar of type '{typeof(T)}'.");
                }

                return scalar.Value switch
                {
                    T item => item,
                    null when default(T) is null => default!,
                    _ => throw new InvalidCastException($"Sequence '{name}' has a value of type '{scalar.Value?.GetType().ToString() ?? "null"}' at index {index}. Expected '{typeof(T)}'.")
                };
            });
        }
    }

    extension(IEnumerable<LogEvent> events)
    {
        public IEnumerable<LogEvent> WhereLogger<TLoggerName>()
        {
            return events.Where(e => e.LoggerIs<TLoggerName>());
        }

        public IEnumerable<LogEvent> WhereMin(Microsoft.Extensions.Logging.LogLevel minLogLevel)
        {
            return events.Where(e => e.Level >= minLogLevel switch
            {
                Microsoft.Extensions.Logging.LogLevel.Trace => LogEventLevel.Verbose,
                Microsoft.Extensions.Logging.LogLevel.Debug => LogEventLevel.Debug,
                Microsoft.Extensions.Logging.LogLevel.Information => LogEventLevel.Information,
                Microsoft.Extensions.Logging.LogLevel.Warning => LogEventLevel.Warning,
                Microsoft.Extensions.Logging.LogLevel.Error => LogEventLevel.Error,
                Microsoft.Extensions.Logging.LogLevel.Critical => LogEventLevel.Fatal,
                Microsoft.Extensions.Logging.LogLevel.None => (LogEventLevel)int.MaxValue,
                _ => throw new ArgumentOutOfRangeException(nameof(minLogLevel), minLogLevel, null)
            });
        }

        public IEnumerable<LogEvent> WhereProperty((string Name, object? Value) property)
        {
            return events.Where(e => e.ScalarEquals(property));
        }

        public IEnumerable<string> Format(string template, IFormatProvider? formatProvider = null)
        {
            return events.Format(new MessageTemplateTextFormatter(template, formatProvider));
        }

        private IEnumerable<string> Format(ITextFormatter formatter)
        {
            return events.Select(e =>
            {
                using var writer = new StringWriter();
                formatter.Format(e, writer);
                return writer.ToString();
            });
        }
    }
}