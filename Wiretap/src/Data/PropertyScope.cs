using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace Wiretap.Data;

/// <summary>Enumerates itself and its enclosing scopes, innermost first.</summary>
public class PropertyScope(
    IReadOnlyDictionary<string, object?> properties,
    IDisposable? scope
) : IDisposable, IEnumerable<PropertyScope>
{
    private static readonly AsyncLocal<PropertyScope?> Ambient = new();

    public static PropertyScope? Current => Ambient.Value;

    public PropertyScope? Parent { get; private set; }

    /// <summary>Enters a fully constructed scope in the current execution context.</summary>
    protected static TScope Push<TScope>(TScope scope) where TScope : PropertyScope
    {
        scope.Parent = Current;
        Ambient.Value = scope;
        return scope;
    }

    internal static PropertyScope Push(ILogger logger, ReadOnlySpan<LogEventProperty> properties)
    {
        // core: Later properties override earlier ones. ToDictionary() rejects duplicate keys.
        var values = new Dictionary<string, object?>(properties.Length);
        foreach (var (name, value) in properties)
        {
            if (ReferenceEquals(value, Wired.FromScope))
            {
                // Resolve against the enclosing scopes before this one becomes current.
                // Omit unavailable properties so predefined events such as Okay
                // remain usable even when no activity supplies their timing.
                if (Current?.TryGetValue(name, out var resolved) == true)
                {
                    values[name] = resolved;
                }
            }
            else
            {
                values[name] = value;
            }
        }

        return Push(new PropertyScope(values, logger.BeginScope(values)));
    }

    public IEnumerator<PropertyScope> GetEnumerator()
    {
        for (var scope = this; scope is not null; scope = scope.Parent)
        {
            yield return scope;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Searches this scope and its ancestors, stopping at the first match, including an explicit null.</summary>
    public virtual bool TryGetValue(string name, out object? value)
    {
        return properties.TryGetValue(name, out value) || Parent?.TryGetValue(name, out value) == true;
    }

    public void Dispose()
    {
        if (Current == this)
        {
            Ambient.Value = Parent;
        }

        try
        {
            OnDispose();
        }
        finally
        {
            scope?.Dispose();
        }
    }

    protected virtual void OnDispose() { }
}
