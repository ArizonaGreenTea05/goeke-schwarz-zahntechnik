using System.Text.RegularExpressions;
using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.SiteBuilder;

/// <summary>
/// Builds the published site: the files of src/Website/wwwroot and one static page per language, rendered from the
/// real components. The pages do not load the .NET runtime: everything the app would draw is already in the HTML, and
/// the menu, the dialogs and the logo animation are plain JavaScript (design-system.js).
/// </summary>
internal sealed class SiteBuild(string root, string folder, SiteOptions options)
{
    // Files of wwwroot that exist only for the app that runs while developing.
    private static readonly string[] DevelopmentFiles = ["index.html", Path.Combine("js", "dev-language.js"), Path.Combine("js", "start.js")];

    public async Task RunAsync()
    {
        var wwwroot = Path.Combine(root, "src", "Website", "wwwroot");
        if (!Directory.Exists(Path.Combine(wwwroot, "design-system")))
        {
            throw new InvalidOperationException("wwwroot/design-system is missing: build src/Website first (it copies the design system).");
        }

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        Paths.Copy(wwwroot, folder, skip: DevelopmentFiles);

        var template = await File.ReadAllTextAsync(Path.Combine(wwwroot, "index.html"));
        await using var rendering = new StaticRendering();
        foreach (var language in Language.All)
        {
            var page = await BuildPageAsync(template, language, rendering);
            var path = Path.Combine(folder, language.PagePath.Replace('/', Path.DirectorySeparatorChar), "index.html");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, page);
        }
    }

    private async Task<string> BuildPageAsync(string template, Language language, StaticRendering rendering)
    {
        var html = Html.RemoveBlocks(template, "wasm");

        // The page's language is in its HTML, not set by a script. Only the home page sends visitors to the language they want.
        var attributes = $"lang=\"{language.Code}\"";
        if (language.PagePath.Length == 0)
        {
            attributes += " data-language-home" + string.Concat(Language.All.Where(other => other != language)
                .Select(other => $" data-page-{other.Code}=\"{language.RelativeUrlTo(other)}\""));
        }

        html = html.Replace("<html lang=\"de\">", $"<html {attributes}>", StringComparison.Ordinal);

        if (options.AllowIndexing)
        {
            html = Html.ReplaceBetween(html, "<!--robots-->", "<!--/robots-->", "<meta name=\"robots\" content=\"index, follow\">");
        }

        // Addresses in the template are relative to the root. A page in a subfolder reaches them with ../
        html = Html.Rebase(html, language.RootPath);

        html = Html.ReplaceBetween(html, "<!--seo-->", "<!--/seo-->", Seo(language));

        // The components write their own addresses (images) relative to their page.
        return Html.ReplaceBetween(html, "<!--prerender-->", "<!--/prerender-->", await rendering.RenderAsync(language));
    }

    /// <summary>What goes into the head of a language's page and needs the site's address.</summary>
    private string Seo(Language language)
    {
        if (options.SiteUrl is null)
        {
            return "";
        }

        // Search engines require absolute addresses here. Each language's page names all of them, itself included.
        var tags = Language.All.Select(other => $"""<link rel="alternate" hreflang="{other.Code}" href="{PageUrl(other)}">""").ToList();
        tags.Add($"""<link rel="alternate" hreflang="x-default" href="{PageUrl(Language.German)}">""");
        return string.Join("\n", tags.Select(tag => "  " + tag));
    }

    private string PageUrl(Language language) => new Uri(options.SiteUrl!, language.PagePath).AbsoluteUri;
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

    /// <summary>Removes the parts between &lt;!--name--&gt; and &lt;!--/name--&gt;, markers included.</summary>
    public static string RemoveBlocks(string html, string name) =>
        Regex.Replace(html, $@"[ \t]*<!--{name}-->.*?<!--/{name}-->[ \t]*\r?\n?", "", RegexOptions.Singleline);

    private static readonly Regex RelativeAddress = new(@"\b(?<attribute>href|src)=""(?![a-z][a-z0-9+.\-]*:|/|#)(?<address>[^""]*)""", RegexOptions.IgnoreCase);

    /// <summary>Puts a prefix such as ../ before every relative address in href and src attributes.</summary>
    public static string Rebase(string html, string prefix) =>
        prefix.Length == 0 ? html : RelativeAddress.Replace(html, match => $"{match.Groups["attribute"].Value}=\"{prefix}{match.Groups["address"].Value}\"");
}
