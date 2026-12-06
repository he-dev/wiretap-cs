namespace Wiretap.Data;

public record ActivityStory(string Value)
{
    public const string Key = "activity.story";

    public static readonly ActivityStory Baseline = new ActivityStory("baseline");
    public static readonly ActivityStory Internal = new ActivityStory("internal");
    public static readonly ActivityStory Metadata = new ActivityStory("metadata");

    public static implicit operator (string Key, string Value)(ActivityStory activityStory) => (Key, activityStory.Value);
}