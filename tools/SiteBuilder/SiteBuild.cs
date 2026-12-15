using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.SiteBuilder;

/// <summary>Turns the published site (a copy of src/Website/wwwroot with the runtime) into the final one.</summary>
/// <param name="AllowIndexing">A production build. Otherwise every page asks search engines not to list it.</param>
internal sealed record SiteOptions(bool AllowIndexing);

internal sealed class SiteBuild(string folder, SiteOptions options)
{
    public async Task RunAsync()
    {
        await using var rendering = new StaticRendering();
        var index = Path.Combine(folder, "index.html");
        var html = await File.ReadAllTextAsync(index);

        // German is the page's default language; js/language.js switches it before the app starts if the visitor prefers another.
        html = Html.ReplaceBetween(html, "<!--prerender-->", "<!--/prerender-->", await rendering.RenderAsync(Language.German));

        if (options.AllowIndexing)
        {
            html = Html.ReplaceBetween(html, "<!--robots-->", "<!--/robots-->", "<meta name=\"robots\" content=\"index, follow\">");
        }

        await File.WriteAllTextAsync(index, html);

        // Publishing compressed the original; a copy of it must not be served instead of the new file.
        foreach (var compressed in new[] { index + ".br", index + ".gz" })
        {
            File.Delete(compressed);
        }
    }
}

internal static class Html
{
    /// <summary>Replaces what is between two markers, which stay in place. Fails if a marker is missing: the build must not silently publish a page without content.</summary>
    public static string ReplaceBetween(string html, string start, string end, string replacement)
    {
        var from = html.IndexOf(start, StringComparison.Ordinal);
        var to = html.IndexOf(end, StringComparison.Ordinal);
        if (from < 0 || to < from)
        {
            throw new InvalidOperationException($"index.html has no {start} … {end} markers.");
        }

        from += start.Length;
        return html[..from] + "\n" + replacement + "\n" + html[to..];
    }
}
