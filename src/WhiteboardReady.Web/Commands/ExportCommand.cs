using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using WhiteboardReady.Core;

namespace WhiteboardReady.Web.Commands;

/// <summary>
/// Renders every page to plain HTML so the site can be hosted for free on GitHub Pages.
/// It starts the real app on a local port and saves each response.
/// </summary>
public static class ExportCommand
{
    public static async Task<int> RunAsync(string[] args)
    {
        var options = new ConfigurationBuilder().AddCommandLine(args).Build();
        var output = Path.GetFullPath(options["out"] ?? "dist");
        var basePath = "/" + (options["base-path"] ?? "").Trim('/');
        if (!basePath.EndsWith('/'))
        {
            basePath += "/";
        }

        if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        {
            if (!File.Exists(Path.Combine(output, ".nojekyll")))
            {
                Console.Error.WriteLine($"{output} is not empty and was not created by this command. Choose another folder.");
                return 1;
            }

            Directory.Delete(output, recursive: true);
        }

        await using var app = WebHost.Build([], builder =>
        {
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Logging.SetMinimumLevel(LogLevel.Warning);
            builder.Services.PostConfigure<SiteOptions>(site =>
            {
                site.BasePath = basePath;
                site.RepositoryUrl = options["repository-url"] ?? site.RepositoryUrl;
            });
        });
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        using var client = new HttpClient { BaseAddress = new Uri(address) };

        CopyFolder(app.Environment.WebRootPath, output);
        await File.WriteAllTextAsync(Path.Combine(output, ".nojekyll"), "");

        ContentCatalog catalog;
        using (var scope = app.Services.CreateScope())
        {
            catalog = scope.ServiceProvider.GetRequiredService<ContentCatalog>();
        }

        string[] pages =
        [
            "",
            "practice/",
            "search/",
            "about/",
            .. catalog.Topics.Select(t => $"topics/{t.Slug}/"),
            .. catalog.Questions.Select(q => $"questions/{q.Id}/")
        ];
        foreach (var page in pages)
        {
            await SaveAsync(client, page, Path.Combine(output, page, "index.html"));
        }

        await SaveAsync(client, "index.json", Path.Combine(output, "index.json"));
        await SaveAsync(client, "not-found", Path.Combine(output, "404.html"), allowNotFound: true);
        await app.StopAsync();

        Console.WriteLine($"Exported {pages.Length} pages to {output} (base path {basePath})");
        return 0;
    }

    private static async Task SaveAsync(HttpClient client, string url, string file, bool allowNotFound = false)
    {
        using var response = await client.GetAsync(url);
        if (!allowNotFound)
        {
            response.EnsureSuccessStatusCode();
        }

        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllBytesAsync(file, await response.Content.ReadAsByteArrayAsync());
    }

    private static void CopyFolder(string source, string target)
    {
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var copy = Path.Combine(target, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy, overwrite: true);
        }
    }
}
