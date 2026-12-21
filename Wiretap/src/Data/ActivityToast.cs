namespace Wiretap.Data;

/// <summary>Represents the <c>activity.toast</c> property.</summary>
public record ActivityToast(string Value) : ILogEventProperty
{
    public const string Name = "activity.toast";

    /// <summary>The activity is about to begin.</summary>
    public static readonly ActivityToast Next = new("next");

    /// <summary>The activity is in progress.</summary>
    public static readonly ActivityToast Info = new("info");

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static implicit operator LogEventProperty(ActivityToast toast)
    {
        return new LogEventProperty(Name, toast.Value);
    }
}
