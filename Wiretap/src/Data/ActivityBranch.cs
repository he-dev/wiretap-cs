namespace Wiretap.Data;

public record ActivityBranch(string Value) : ILogEventProperty
{
    public const string Name = "activity.branch";

    public static ActivityBranch Default { get; } = new(nameof(Default));

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static ActivityBranch Of<TWhen>() => new(typeof(TWhen).Name);

    public static implicit operator LogEventProperty(ActivityBranch branch)
    {
        return new LogEventProperty(Name, branch.Value);
    }
}
