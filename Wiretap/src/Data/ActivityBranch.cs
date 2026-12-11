namespace Wiretap.Data;

public record ActivityBranch(string Value)
{
    public const string Name = "activity.branch";

    public static ActivityBranch Unset { get; } = new(nameof(Unset));
    public static ActivityBranch Main { get; } = new(nameof(Main));
    public static ActivityBranch WhenCrash { get; } = new(nameof(WhenCrash));

    public static implicit operator (string Name, object? Value)(ActivityBranch content) => (Name, content.Value);
}