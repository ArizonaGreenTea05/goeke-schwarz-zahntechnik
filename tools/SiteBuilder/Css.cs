using System.Text.RegularExpressions;

namespace GoekeSchwarz.SiteBuilder;

/// <summary>
/// The stylesheets of the page template as one block of CSS for a &lt;style&gt; element. A stylesheet file is a request
/// that must finish before anything is drawn, and the design system's entry file only imports three more: four requests
/// one after another. The CSS is about 20 KB, which compresses to 5 KB, so it goes into the page itself.
/// </summary>
internal sealed partial class Css
{
    private readonly string css;

    private Css(string css) => this.css = css;

    /// <summary>Reads the stylesheets linked between the &lt;!--styles--&gt; markers of the template, in order.</summary>
    public static Css Load(string wwwroot, string template)
    {
        var start = template.IndexOf("<!--styles-->", StringComparison.Ordinal);
        var end = template.IndexOf("<!--/styles-->", StringComparison.Ordinal);
        if (start < 0 || end < start)
        {
            throw new InvalidOperationException("index.html has no <!--styles--> … <!--/styles--> markers.");
        }

        var links = Stylesheet().Matches(template[start..end]).Select(match => match.Groups["address"].Value).ToList();
        if (links.Count == 0)
        {
            throw new InvalidOperationException("index.html links no stylesheet between its <!--styles--> markers.");
        }

        var css = string.Concat(links.Select(link => Read(wwwroot, Path.Combine(wwwroot, link.Replace('/', Path.DirectorySeparatorChar)))));
        return new Css(Minify(css));
    }

    /// <summary>The CSS for a page whose files are reached with the given prefix ("" or "../").</summary>
    public string For(string rootPath) => css.Replace(Marker, rootPath, StringComparison.Ordinal);

    // The addresses in url() are made relative to wwwroot when a file is read, and the page's prefix is put in front later.
    private const string Marker = "\u0001ROOT\u0001";

    /// <summary>A stylesheet with its @imports in place and the addresses in url() relative to wwwroot.</summary>
    private static string Read(string wwwroot, string file)
    {
        var folder = Path.GetDirectoryName(file)!;
        var css = File.ReadAllText(file);
        css = Import().Replace(css, match => Read(wwwroot, Path.GetFullPath(Path.Combine(folder, match.Groups["address"].Value))));
        return Url().Replace(css, match =>
        {
            var address = match.Groups["address"].Value.Trim('\'', '"');
            if (address.StartsWith("data:") || address.StartsWith('#') || address.Contains("://") || address.StartsWith('/'))
            {
                return match.Value;
            }

            var relative = Path.GetRelativePath(wwwroot, Path.GetFullPath(Path.Combine(folder, address))).Replace(Path.DirectorySeparatorChar, '/');
            return $"url({Marker}{relative})";
        });
    }

    /// <summary>Removes comments and the line breaks and indentation between declarations. Nothing else is touched.</summary>
    private static string Minify(string css)
    {
        css = Comment().Replace(css, "");
        css = Whitespace().Replace(css, " ");
        return css.Trim();
    }

    [GeneratedRegex(@"<link\s[^>]*rel=""stylesheet""[^>]*href=""(?<address>[^""]+)""")]
    private static partial Regex Stylesheet();

    [GeneratedRegex(@"@import\s+(?:url\()?[""']?(?<address>[^""')]+)[""']?\)?\s*;")]
    private static partial Regex Import();

    [GeneratedRegex(@"url\(\s*(?<address>[^)]*?)\s*\)")]
    private static partial Regex Url();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"\s*\n\s*")]
    private static partial Regex Whitespace();
}
