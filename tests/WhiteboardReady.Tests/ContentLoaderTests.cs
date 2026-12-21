using WhiteboardReady.Core;

namespace WhiteboardReady.Tests;

public sealed class ContentLoaderTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("content-tests-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Loads_questions_ordered_by_level()
    {
        AddTopic("csharp");
        AddQuestion("csharp/a-hard-one", "senior");
        AddQuestion("csharp/b-easy-one", "junior");

        var catalog = ContentLoader.Load(_root);

        Assert.Equal(["csharp/b-easy-one", "csharp/a-hard-one"], catalog.Questions.Select(q => q.Id));
        var (previous, next) = catalog.Neighbours(catalog.Questions[0]);
        Assert.Null(previous);
        Assert.Equal("csharp/a-hard-one", next?.Id);
    }

    [Fact]
    public void Reports_every_problem_at_once()
    {
        AddTopic("csharp");
        AddQuestion("csharp/bad-level", "guru");
        AddQuestion("csharp/numeric-level", "2");
        AddQuestion("csharp/broken-link", "mid", related: "csharp/missing");
        AddQuestion("csharp/Bad_Name", "mid");
        Write("csharp/no-front-matter", "Just text");
        Directory.CreateDirectory(Path.Combine(_root, "empty-topic"));

        var exception = Assert.Throws<ContentException>(() => ContentLoader.Load(_root));

        Assert.Equal(6, exception.Errors.Count);
    }

    [Fact]
    public void A_new_question_from_the_template_is_valid()
    {
        AddTopic("csharp");
        var title = "What's new: C# and \"spans\"?";
        Write("csharp/" + QuestionTemplate.Slugify(title), QuestionTemplate.Create(title, Level.Mid));

        var question = Assert.Single(ContentLoader.Load(_root).Questions);

        Assert.Equal("csharp/whats-new-csharp-and-spans", question.Id);
        Assert.Equal(title, question.Title);
        Assert.Equal(Level.Mid, question.Level);
    }

    private void AddTopic(string slug)
    {
        Directory.CreateDirectory(Path.Combine(_root, slug));
        Write($"{slug}/_topic", "---\ntitle: Topic\norder: 1\n---\n");
    }

    private void AddQuestion(string id, string level, string related = "") =>
        Write(id, $"---\ntitle: Question\nlevel: {level}\nsummary: Short\nrelated: [{related}]\n---\nAnswer");

    private void Write(string id, string text) => File.WriteAllText(Path.Combine(_root, id + ".md"), text);
}
