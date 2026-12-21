using Markdig;

namespace WhiteboardReady.Core;

public static class MarkdownRenderer
{
    // Raw HTML is disabled so a contributed question cannot inject scripts into the site.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables()
        .UseAutoIdentifiers()
        .DisableHtml()
        .Build();

    public static string ToHtml(string markdown) => Markdown.ToHtml(markdown, Pipeline);
}
