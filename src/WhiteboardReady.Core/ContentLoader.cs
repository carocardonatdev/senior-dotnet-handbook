using System.Globalization;
using System.Text.RegularExpressions;

namespace WhiteboardReady.Core;

/// <summary>Thrown when content files are invalid. Lists every problem, not just the first one.</summary>
public sealed class ContentException(IReadOnlyList<string> errors)
    : Exception("Invalid content:" + Environment.NewLine + string.Join(Environment.NewLine, errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>Builds a <see cref="ContentCatalog"/> from the <c>content/</c> folder.</summary>
public static partial class ContentLoader
{
    public const string TopicFileName = "_topic.md";

    public static ContentCatalog Load(string contentPath)
    {
        var errors = new List<string>();
        var topics = new List<Topic>();
        var questions = new List<Question>();

        foreach (var folder in Directory.EnumerateDirectories(contentPath).Order(StringComparer.Ordinal))
        {
            var topic = ReadTopic(folder, errors);
            if (topic is null)
            {
                continue;
            }

            topics.Add(topic);
            foreach (var file in Directory.EnumerateFiles(folder, "*.md").Order(StringComparer.Ordinal))
            {
                if (Path.GetFileName(file) != TopicFileName && ReadQuestion(file, topic, errors) is { } question)
                {
                    questions.Add(question);
                }
            }
        }

        var ids = questions.Select(q => q.Id).ToHashSet();
        foreach (var question in questions)
        {
            errors.AddRange(question.RelatedIds
                .Where(id => !ids.Contains(id))
                .Select(id => $"{question.Id}.md: related question '{id}' does not exist"));
        }

        return errors.Count == 0 ? new ContentCatalog(topics, questions) : throw new ContentException(errors);
    }

    public static bool IsValidSlug(string slug) => SlugPattern().IsMatch(slug);

    private static Topic? ReadTopic(string folder, List<string> errors)
    {
        var slug = Path.GetFileName(folder);
        var name = $"{slug}/{TopicFileName}";
        var file = Path.Combine(folder, TopicFileName);
        if (!File.Exists(file))
        {
            errors.Add($"{name}: missing. Every topic folder needs one");
            return null;
        }

        if (Read(file, name, errors) is not { } matter)
        {
            return null;
        }

        var before = errors.Count;
        CheckSlug(slug, name, errors);
        Require(matter, "title", name, errors);
        if (!int.TryParse(matter.Get("order"), CultureInfo.InvariantCulture, out var order))
        {
            errors.Add($"{name}: 'order' must be a whole number");
        }

        return errors.Count == before
            ? new Topic(slug, matter.Get("title"), matter.Get("description"), order,
                matter.Get("group"), matter.Get("icon"))
            : null;
    }

    private static Question? ReadQuestion(string file, Topic topic, List<string> errors)
    {
        var slug = Path.GetFileNameWithoutExtension(file);
        var name = $"{topic.Slug}/{slug}.md";
        if (Read(file, name, errors) is not { } matter)
        {
            return null;
        }

        var before = errors.Count;
        CheckSlug(slug, name, errors);
        Require(matter, "title", name, errors);
        Require(matter, "summary", name, errors);

        var levelText = matter.Get("level");
        if (!TryParseLevel(levelText, out var level))
        {
            errors.Add($"{name}: 'level' must be junior, mid or senior, but was '{levelText}'");
        }

        if (matter.Body.Length == 0)
        {
            errors.Add($"{name}: the answer is empty");
        }

        return errors.Count == before
            ? new Question(slug, topic, matter.Get("title"), level, matter.Get("summary"),
                matter.GetList("tags"), matter.GetList("related"), matter.Body)
            : null;
    }

    /// <summary>Accepts level names only; <c>Enum.TryParse</c> alone would also accept numbers.</summary>
    public static bool TryParseLevel(string text, out Level level)
    {
        level = default;
        return text.Length > 0 && text.All(char.IsAsciiLetter) && Enum.TryParse(text, ignoreCase: true, out level);
    }

    private static FrontMatter? Read(string file, string name, List<string> errors)
    {
        try
        {
            return FrontMatter.Parse(File.ReadAllText(file));
        }
        catch (FormatException exception)
        {
            errors.Add($"{name}: {exception.Message}");
            return null;
        }
    }

    private static void Require(FrontMatter matter, string key, string name, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(matter.Get(key)))
        {
            errors.Add($"{name}: '{key}' is required");
        }
    }

    private static void CheckSlug(string slug, string name, List<string> errors)
    {
        if (!IsValidSlug(slug))
        {
            errors.Add($"{name}: names may only use lowercase letters, digits and hyphens");
        }
    }

    [GeneratedRegex(@"\A[a-z0-9]+(-[a-z0-9]+)*\z")]
    private static partial Regex SlugPattern();
}
