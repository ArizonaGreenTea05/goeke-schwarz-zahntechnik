using System.Text.RegularExpressions;
using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using System.Xml.Linq;
using GoekeSchwarz.Website;
using GoekeSchwarz.Website.Data;
using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.SiteBuilder;

/// <summary>
/// Builds the published site: the files of src/Website/wwwroot and every page (home, Impressum, privacy policy) in
/// every language as static HTML, rendered from the real components. The pages do not load the .NET runtime: everything the app would draw is already in the HTML, and
/// the menu, the dialogs and the logo animation are plain JavaScript (design-system.js).
/// </summary>
internal sealed class SiteBuild(string root, string folder, SiteOptions options)
{
    private Css stylesheets = null!;

    // Files of wwwroot that exist only for the app that runs while developing.
    private static readonly string[] DevelopmentFiles = ["index.html", Path.Combine("js", "dev-language.js"), Path.Combine("js", "start.js")];

    // The stylesheets are inside the pages (see Styles), so the files are not published.
    private static readonly string[] InlinedFiles = [Path.Combine("css", "fonts.css"), Path.Combine("css", "site.css"), Path.Combine("design-system", "css"), Path.Combine("design-system", "tokens")];

    public async Task RunAsync()
    {
        var wwwroot = Path.Combine(root, "src", "Website", "wwwroot");
        if (!Directory.Exists(Path.Combine(wwwroot, "design-system")))
        {
            throw new InvalidOperationException("wwwroot/design-system is missing: build src/Website first (it copies the design system).");
        }

        // Search engines may only list the site once the Impressum and the privacy policy are complete (§ 5 DDG, Art. 13 GDPR).
        // A build for localhost is not published: the Lighthouse check needs --index for its SEO audit.
        var open = SiteData.Legal.OpenPoints.ToList();
        if (options.AllowIndexing && options.SiteUrl is not { IsLoopback: true } && open.Count > 0)
        {
            throw new InvalidOperationException($"A production build (--index) needs a complete Impressum and privacy policy. Still open in src/Website/Data/legal.json: {string.Join(", ", open)}.");
        }

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        Paths.Copy(wwwroot, folder, skip: [.. DevelopmentFiles, .. InlinedFiles]);

        var template = await File.ReadAllTextAsync(Path.Combine(wwwroot, "index.html"));
        stylesheets = Css.Load(wwwroot, template);
        await using var rendering = new StaticRendering();
        foreach (var page in SitePage.All)
        {
            foreach (var language in Language.All)
            {
                var html = await BuildPageAsync(template, page, language, rendering);
                var path = Path.Combine(folder, page.Path(language).Replace('/', Path.DirectorySeparatorChar), "index.html");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllTextAsync(path, html);
            }
        }

        await File.WriteAllTextAsync(Path.Combine(folder, "robots.txt"), Robots());
        if (options.SiteUrl is not null)
        {
            await File.WriteAllTextAsync(Path.Combine(folder, "sitemap.xml"), Sitemap());
        }

        if (options.CustomDomain is { } domain)
        {
            await File.WriteAllTextAsync(Path.Combine(folder, "CNAME"), domain + "\n");
        }
    }

    /// <summary>
    /// Crawling is allowed: whether a page is listed is decided by its robots meta tag (noindex until go-live), which a
    /// crawler can only read if it may fetch the page. Only the pull request previews are kept out of the crawl.
    /// Crawlers read this file at the root of a domain only; elsewhere it is harmless.
    /// </summary>
    private string Robots()
    {
        var lines = new List<string> { "User-agent: *", "Allow: /" };
        if (options.SiteUrl is { } site)
        {
            lines.Add($"Disallow: {site.AbsolutePath}pr/");
            lines.Add("");
            lines.Add($"Sitemap: {new Uri(site, "sitemap.xml").AbsoluteUri}");
        }

        return string.Join("\n", lines) + "\n";
    }

    /// <summary>Every page in every language, each naming its other languages (xhtml:link), as Google asks for.</summary>
    private string Sitemap()
    {
        XNamespace sitemap = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XNamespace xhtml = "http://www.w3.org/1999/xhtml";
        var urls = SitePage.All.SelectMany(page => Language.All.Select(language => new XElement(sitemap + "url",
            new XElement(sitemap + "loc", PageUrl(page, language)),
            Language.All.Select(other => AlternateLink(xhtml, other.Code, PageUrl(page, other))),
            AlternateLink(xhtml, "x-default", PageUrl(page, Language.German)))));

        var document = new XDocument(new XDeclaration("1.0", "utf-8", null),
            new XElement(sitemap + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", xhtml), urls));
        return document.Declaration + "\n" + document.ToString() + "\n";
    }

    private static XElement AlternateLink(XNamespace xhtml, string language, string address) =>
        new(xhtml + "link", new XAttribute("rel", "alternate"), new XAttribute("hreflang", language), new XAttribute("href", address));

    private async Task<string> BuildPageAsync(string template, SitePage page, Language language, StaticRendering rendering)
    {
        var html = Html.RemoveBlocks(template, "wasm");

        // The page's language is in its HTML, not set by a script. Only the German home page (the site's root) sends
        // visitors to the language they want.
        var attributes = $"lang=\"{language.Code}\"";
        if (page.Path(language).Length == 0)
        {
            attributes += " data-language-home" + string.Concat(Language.All.Where(other => other != language)
                .Select(other => $" data-page-{other.Code}=\"{page.RelativeUrl(language, page, other)}\""));
        }

        html = html.Replace("<html lang=\"de\">", $"<html {attributes}>", StringComparison.Ordinal);

        if (options.AllowIndexing)
        {
            html = Html.ReplaceBetween(html, "<!--robots-->", "<!--/robots-->", "<meta name=\"robots\" content=\"index, follow\">");
        }

        // Addresses in the template are relative to the root. A page in a subfolder reaches them with ../
        var root = page.RootPath(language);
        html = Html.Rebase(html, root);
        html = Html.ReplaceBetween(html, "<!--styles-->", "<!--/styles-->", $"<style>{stylesheets.For(root)}</style>");

        html = Html.ReplaceBetween(html, "<!--title-->", "<!--/title-->", $"<title>{Encode(SiteData.Seo.For(page).Title.For(language))}</title>");
        html = Html.ReplaceBetween(html, "<!--seo-->", "<!--/seo-->", Seo(page, language));

        // The components write their own addresses (images, links) relative to their page.
        return Html.ReplaceBetween(html, "<!--prerender-->", "<!--/prerender-->", await rendering.RenderAsync(page, language));
    }

    /// <summary>What goes into the head of a page besides the title: description, link preview tags, and the tags that need the site's address.</summary>
    private string Seo(SitePage page, Language language)
    {
        var seo = SiteData.Seo;
        var title = Encode(seo.For(page).Title.For(language));
        var description = Encode(seo.For(page).Description.For(language));
        var tags = new List<string>
        {
            $"""<meta name="description" content="{description}">""",
        };

        // Search engines require absolute addresses in these. Each language's page names all of them, itself included.
        if (options.SiteUrl is not null)
        {
            tags.Add($"""<link rel="canonical" href="{PageUrl(page, language)}">""");
            tags.AddRange(Language.All.Select(other => $"""<link rel="alternate" hreflang="{other.Code}" href="{PageUrl(page, other)}">"""));
            tags.Add($"""<link rel="alternate" hreflang="x-default" href="{PageUrl(page, Language.German)}">""");
        }

        // Link previews (Open Graph is read by most messengers and social networks, the twitter tags by X).
        tags.Add($"""<meta property="og:type" content="website">""");
        tags.Add($"""<meta property="og:site_name" content="{Encode(SiteData.Contact.Company)}">""");
        tags.Add($"""<meta property="og:title" content="{title}">""");
        tags.Add($"""<meta property="og:description" content="{description}">""");
        tags.Add($"""<meta property="og:locale" content="{language.Locale}">""");
        tags.AddRange(Language.All.Where(other => other != language).Select(other => $"""<meta property="og:locale:alternate" content="{other.Locale}">"""));
        tags.Add($"""<meta name="twitter:card" content="{(options.SiteUrl is null ? "summary" : "summary_large_image")}">""");
        tags.Add($"""<meta name="twitter:title" content="{title}">""");
        tags.Add($"""<meta name="twitter:description" content="{description}">""");
        if (options.SiteUrl is { } site)
        {
            var image = new Uri(site, ShareImage).AbsoluteUri;
            var alt = Encode(seo.ShareImageAlt.For(language));
            tags.Add($"""<meta property="og:url" content="{PageUrl(page, language)}">""");
            tags.Add($"""<meta property="og:image" content="{image}">""");
            tags.Add($"""<meta property="og:image:type" content="image/png">""");
            tags.Add($"""<meta property="og:image:width" content="1200">""");
            tags.Add($"""<meta property="og:image:height" content="630">""");
            tags.Add($"""<meta property="og:image:alt" content="{alt}">""");
            tags.Add($"""<meta name="twitter:image" content="{image}">""");
            tags.Add($"""<meta name="twitter:image:alt" content="{alt}">""");
        }

        // The company is described once, on the home page, which the Business Profile links to.
        if (page == SitePage.Home)
        {
            tags.Add($"""<script type="application/ld+json">{StructuredData(language)}</script>""");
        }

        return string.Join("\n", tags.Select(tag => "  " + tag));
    }

    private static readonly JsonSerializerOptions JsonLdOptions = new()
    {
        // Umlauts stay readable; <, >, & and ' are still escaped, so the text cannot end the script element.
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };

    /// <summary>
    /// The company as schema.org LocalBusiness (JSON-LD), so search engines can show address, phone and hours and match the
    /// page to the Business Profile. It is written from the same files as the visible contact section (Data/contact.json),
    /// so the two cannot differ. The fax number and the number of employees are not included: they are not confirmed yet.
    /// </summary>
    private string StructuredData(Language language)
    {
        var contact = SiteData.Contact;
        var business = new JsonObject
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "LocalBusiness",
            ["name"] = contact.Company,
            ["description"] = SiteData.Seo.Description.For(language),
            ["telephone"] = contact.InternationalPhone,
            ["email"] = contact.PublicEmail,
            ["address"] = new JsonObject
            {
                ["@type"] = "PostalAddress",
                ["streetAddress"] = contact.Street,
                ["postalCode"] = contact.PostalCode,
                ["addressLocality"] = contact.City,
                ["addressCountry"] = "DE",
            },
            ["openingHoursSpecification"] = new JsonArray(contact.OfficeHours.Select(hours => (JsonNode)new JsonObject
            {
                ["@type"] = "OpeningHoursSpecification",
                ["dayOfWeek"] = new JsonArray(hours.Days.Select(day => (JsonNode)day.ToString()).ToArray()),
                ["opens"] = hours.Opens.ToString("HH:mm"),
                ["closes"] = hours.Closes.ToString("HH:mm"),
            }).ToArray()),
        };

        if (options.SiteUrl is { } site)
        {
            business["@id"] = new Uri(site, "#business").AbsoluteUri;
            business["url"] = site.AbsoluteUri;
            business["logo"] = new Uri(site, "images/icons/icon-192.png").AbsoluteUri;
            business["image"] = new Uri(site, ShareImage).AbsoluteUri;
        }

        if (contact.SameAs is { Count: > 0 } profiles)
        {
            business["sameAs"] = new JsonArray(profiles.Select(profile => (JsonNode)profile).ToArray());
        }

        return business.ToJsonString(JsonLdOptions);
    }

    /// <summary>The picture in link previews: 1200 x 630, made by tools/generate-images.</summary>
    private const string ShareImage = "images/share.png";

    private string PageUrl(SitePage page, Language language) => new Uri(options.SiteUrl!, page.Path(language)).AbsoluteUri;

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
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
