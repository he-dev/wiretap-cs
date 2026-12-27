using System.Runtime.CompilerServices;

namespace Wiretap.Data;

/// <summary>Represents the <c>activity.toast</c> property.</summary>
public readonly record struct ActivityToast(string Value) : ILogEventProperty
{
    public const string Name = "activity.toast";

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static ActivityToast FromCaller([CallerMemberName] string toast = "") => new ActivityToast(toast);

    public static implicit operator LogEventProperty(ActivityToast toast)
    {
        return new LogEventProperty(Name, toast.Value);
    }
}
