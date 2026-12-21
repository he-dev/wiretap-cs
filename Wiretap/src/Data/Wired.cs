namespace Wiretap.Data;

public static class Wired
{
    /// <summary>Looks up a value by property or placeholder name, starting at the innermost scope.</summary>
    /// <remarks>
    /// Event properties resolve against the enclosing scopes before the event scope is pushed.
    /// Message arguments then see the event properties first, including any captured timing values.
    /// <para>
    /// Unresolved scope properties are silently omitted, allowing predefined events
    /// to be logged even when no activity supplies their timing information.
    /// Unresolved message arguments render as <c>{property.name: not-in-scope}</c>,
    /// making missing values visible in the message.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// logger.Wired.Okay.LogInformation("Finished in {activity.duration_ms} ms.", Wired.FromScope);
    /// </code>
    /// </example>
    public static readonly object FromScope = new ScopeReference();

    internal sealed class ScopeReference;
}
