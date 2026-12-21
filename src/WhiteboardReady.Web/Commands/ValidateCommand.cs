using WhiteboardReady.Core;

namespace WhiteboardReady.Web.Commands;

public static class ValidateCommand
{
    public static int Run()
    {
        var catalog = ContentLoader.Load(ContentLocator.Find(Directory.GetCurrentDirectory()));
        Console.WriteLine($"Content is valid: {catalog.Questions.Count} questions in {catalog.Topics.Count} topics.");
        return 0;
    }
}
