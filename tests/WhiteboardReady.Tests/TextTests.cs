using WhiteboardReady.Core;

namespace WhiteboardReady.Tests;

public sealed class TextTests
{
    [Theory]
    [InlineData("What is C#?", "what-is-csharp")]
    [InlineData("¿Qué es inyección?", "que-es-inyeccion")]
    [InlineData("  async / await  ", "async-await")]
    public void Slugs_are_url_friendly(string title, string expected)
    {
        Assert.Equal(expected, QuestionTemplate.Slugify(title));
    }

    [Fact]
    public void Front_matter_keeps_colons_and_removes_quotes()
    {
        var matter = FrontMatter.Parse("---\r\ntitle: \"SOLID: why?\"\r\ntags: [a, 'b']\r\n---\r\nBody\r\n");

        Assert.Equal("SOLID: why?", matter.Get("title"));
        Assert.Equal(["a", "b"], matter.GetList("tags"));
        Assert.Equal("Body", matter.Body);
    }

    [Fact]
    public void Raw_html_in_an_answer_is_escaped()
    {
        Assert.DoesNotContain("<script", MarkdownRenderer.ToHtml("Hi <script>alert(1)</script>"));
    }
}
