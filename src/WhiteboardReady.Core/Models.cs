namespace WhiteboardReady.Core;

public enum Level
{
    Junior,
    Mid,
    Senior
}

/// <summary>A folder under <c>content/</c>, described by its <c>_topic.md</c> file.</summary>
public sealed record Topic(string Slug, string Title, string Description, int Order, string Group = "", string Icon = "");

/// <summary>A single Markdown file inside a topic folder.</summary>
public sealed record Question(
    string Slug,
    Topic Topic,
    string Title,
    Level Level,
    string Summary,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> RelatedIds,
    string Body)
{
    /// <summary>Stable identifier, also used in URLs: <c>topic/question</c>.</summary>
    public string Id => $"{Topic.Slug}/{Slug}";
}
