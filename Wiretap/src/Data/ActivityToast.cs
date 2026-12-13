namespace Wiretap.Data;

/// <summary>Represents the <c>activity.toast</c> property.</summary>
public record ActivityToast(string Value)
{
    public const string Name = "activity.toast";

    /// <summary>The activity is about to begin.</summary>
    public static readonly ActivityToast Next = new(nameof(Next));

    /// <summary>The activity was prevented from starting.</summary>
    public static readonly ActivityToast Veto = new(nameof(Veto));

    /// <summary>The activity is in progress.</summary>
    public static readonly ActivityToast Info = new(nameof(Info));

    /// <summary>The activity completed successfully.</summary>
    public static readonly ActivityToast Okay = new(nameof(Okay));

    /// <summary>The activity encountered an error during execution.</summary>
    public static readonly ActivityToast Fail = new(nameof(Fail));

    public static implicit operator (string Name, object? Value)(ActivityToast activityToast) => (Name, activityToast.Value);
}