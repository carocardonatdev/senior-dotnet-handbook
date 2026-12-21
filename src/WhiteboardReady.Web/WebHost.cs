using WhiteboardReady.Core;
using WhiteboardReady.Web.Components;

namespace WhiteboardReady.Web;

/// <summary>Builds the web app. Shared by the normal run and the static export.</summary>
public static class WebHost
{
    public static WebApplication Build(string[] args, Action<WebApplicationBuilder>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        var contentPath = ContentLocator.Find(builder.Environment.ContentRootPath);

        builder.Services.AddRazorComponents();
        builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection("Site"));

        if (builder.Environment.IsDevelopment())
        {
            // Re-read the files on every request: save a question, refresh, see it.
            builder.Services.AddScoped(_ => ContentLoader.Load(contentPath));
        }
        else
        {
            // Load once, before the app starts, so invalid content fails fast.
            builder.Services.AddSingleton(ContentLoader.Load(contentPath));
        }

        configure?.Invoke(builder);

        var app = builder.Build();
        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAntiforgery();

        // Search and practice mode run in the browser on top of this index.
        app.MapGet("/index.json", (ContentCatalog catalog) => catalog.Questions.Select(q => new
        {
            q.Id,
            q.Title,
            q.Summary,
            Level = q.Level.ToString().ToLowerInvariant(),
            Topic = q.Topic.Slug,
            TopicTitle = q.Topic.Title,
            q.Tags
        }));
        app.MapRazorComponents<App>();

        return app;
    }
}
