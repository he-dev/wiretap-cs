namespace Wiretap.Data;

public record ActivityStory(string Value)
{
    public const string Name = "activity.story";

    public static readonly ActivityStory Baseline = new ActivityStory("baseline");
    public static readonly ActivityStory Internal = new ActivityStory("internal");
    public static readonly ActivityStory Metadata = new ActivityStory("metadata");

    public static implicit operator LogEventProperty(ActivityStory story)
    {
        return new LogEventProperty(Name, story.Value);
    }
}
