namespace Wiretap.Data;

public readonly record struct ActivityStory(string Value) : ILogEventProperty
{
    public const string Name = "activity.story";

    public static readonly ActivityStory Baseline = new ActivityStory("baseline");
    public static readonly ActivityStory Internal = new ActivityStory("internal");
    public static readonly ActivityStory Metadata = new ActivityStory("metadata");

    string ILogEventProperty.Name => Name;

    object ILogEventProperty.Value => Value;

    public static implicit operator LogEventProperty(ActivityStory story)
    {
        return new LogEventProperty(Name, story.Value);
    }
}
