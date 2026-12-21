using WhiteboardReady.Core;
using WhiteboardReady.Web;
using WhiteboardReady.Web.Commands;

try
{
    switch (args.FirstOrDefault())
    {
        case "new":
            return NewQuestionCommand.Run(args[1..]);
        case "validate":
            return ValidateCommand.Run();
        case "export":
            return await ExportCommand.RunAsync(args[1..]);
        default:
            await WebHost.Build(args).RunAsync();
            return 0;
    }
}
catch (ContentException exception)
{
    Console.Error.WriteLine($"Found {exception.Errors.Count} problem(s) in content/:");
    foreach (var error in exception.Errors)
    {
        Console.Error.WriteLine($"  {error}");
    }

    return 1;
}
