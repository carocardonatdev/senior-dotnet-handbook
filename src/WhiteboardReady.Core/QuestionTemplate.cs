using System.Globalization;
using System.Text;

namespace WhiteboardReady.Core;

/// <summary>Creates the file for a new question.</summary>
public static class QuestionTemplate
{
    public static string Slugify(string title)
    {
        var slug = new StringBuilder();
        foreach (var c in title.Replace("C#", "csharp").Normalize(NormalizationForm.FormD).ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                slug.Append(c);
            }
            else if (c is not ('\'' or '’')
                && CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                && slug.Length > 0
                && slug[^1] != '-')
            {
                slug.Append('-');
            }
        }

        return slug.ToString().TrimEnd('-');
    }

    public static string Create(string title, Level level) =>
        $"""
        ---
        title: {title}
        level: {level.ToString().ToLowerInvariant()}
        summary: TODO the answer in one or two sentences
        tags: []
        related: []
        ---

        TODO explain the answer.

        ## Example

        ```csharp
        // TODO
        ```

        ## Likely follow-up

        **TODO a question the interviewer may ask next?** TODO and its answer.

        """.ReplaceLineEndings("\n");
}
