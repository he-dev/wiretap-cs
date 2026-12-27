namespace Wiretap.Data;

public readonly record struct ActivityBranch(string Value) : ILogEventProperty
{
    public const string Name = "activity.branch";

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static ActivityBranch When(string branch) => new("$When{branch}");

    public static implicit operator LogEventProperty(ActivityBranch branch)
    {
        return new LogEventProperty(Name, branch.Value);
    }
}