using WhiteboardReady.Core;

namespace WhiteboardReady.Web.Commands;

public static class NewQuestionCommand
{
    public static int Run(string[] args)
    {
        if (args is not [var topic, var levelText, var title] || !ContentLoader.TryParseLevel(levelText, out var level))
        {
            Console.Error.WriteLine("""Usage: new <topic> <junior|mid|senior> "<question>" """);
            return 1;
        }

        var contentPath = ContentLocator.Find(Directory.GetCurrentDirectory());
        if (!ContentLoader.IsValidSlug(topic) || !Directory.Exists(Path.Combine(contentPath, topic)))
        {
            Console.Error.WriteLine($"Topic '{topic}' does not exist. Create content/{topic}/{ContentLoader.TopicFileName} first.");
            return 1;
        }

        var slug = QuestionTemplate.Slugify(title);
        if (slug.Length == 0)
        {
            Console.Error.WriteLine("The question needs at least one letter or digit.");
            return 1;
        }

        var file = Path.Combine(contentPath, topic, slug + ".md");
        if (File.Exists(file))
        {
            Console.Error.WriteLine($"{file} already exists.");
            return 1;
        }

        File.WriteAllText(file, QuestionTemplate.Create(title, level));
        Console.WriteLine($"Created {file}");
        return 0;
    }
}
