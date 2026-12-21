namespace WhiteboardReady.Web;

/// <summary>Bound from the <c>Site</c> section of appsettings.json.</summary>
public sealed class SiteOptions
{
    public string Name { get; set; } = "Senior .NET Handbook";

    public string Author { get; set; } = "";

    public string Description { get; set; } = "";

    /// <summary>When set, question pages link to their source file on GitHub.</summary>
    public string RepositoryUrl { get; set; } = "";

    /// <summary>Path the site is served under: <c>/</c> locally, <c>/repo-name/</c> on GitHub Pages.</summary>
    public string BasePath { get; set; } = "/";
}
