namespace WhiteboardReady.Core;

/// <summary>All topics and questions, in display order. Immutable once loaded.</summary>
public sealed class ContentCatalog
{
    private readonly Dictionary<string, Question> _byId;
    private readonly ILookup<string, Question> _byTopic;

    public ContentCatalog(IEnumerable<Topic> topics, IEnumerable<Question> questions)
    {
        Topics = topics.OrderBy(t => t.Order).ThenBy(t => t.Title, StringComparer.Ordinal).ToArray();
        Questions = questions
            .OrderBy(q => q.Topic.Order)
            .ThenBy(q => q.Topic.Title, StringComparer.Ordinal)
            .ThenBy(q => q.Level)
            .ThenBy(q => q.Title, StringComparer.Ordinal)
            .ToArray();
        _byId = Questions.ToDictionary(q => q.Id);
        _byTopic = Questions.ToLookup(q => q.Topic.Slug);
    }

    public IReadOnlyList<Topic> Topics { get; }

    public IReadOnlyList<Question> Questions { get; }

    public Topic? FindTopic(string slug) => Topics.FirstOrDefault(t => t.Slug == slug);

    public Question? FindQuestion(string id) => _byId.GetValueOrDefault(id);

    public IEnumerable<Question> InTopic(string slug) => _byTopic[slug];

    public int Count(string topicSlug, Level level) => _byTopic[topicSlug].Count(q => q.Level == level);

    /// <summary>The questions before and after this one within the same topic.</summary>
    public (Question? Previous, Question? Next) Neighbours(Question question)
    {
        var siblings = InTopic(question.Topic.Slug).ToList();
        var index = siblings.FindIndex(q => q.Id == question.Id);
        return (siblings.ElementAtOrDefault(index - 1), siblings.ElementAtOrDefault(index + 1));
    }
}
