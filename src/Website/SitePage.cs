using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.Website;

/// <summary>
/// A page of the published site. Each exists once per language: the home page in the language's folder ("" or "en/"),
/// the others in a folder below it, named in that language ("impressum/", "en/legal-notice/").
/// </summary>
/// <param name="Folders">The page's folder in each language, below the language's folder; "" for the home page.</param>
public sealed record SitePage(string Key, IReadOnlyDictionary<string, string> Folders)
{
    public static SitePage Home { get; } = new("home", new Dictionary<string, string> { ["de"] = "", ["en"] = "" });

    /// <summary>The Impressum (§ 5 DDG). Like the privacy policy, it has its own address, linked from every page.</summary>
    public static SitePage LegalNotice { get; } = new("legal-notice", new Dictionary<string, string> { ["de"] = "impressum/", ["en"] = "legal-notice/" });

    public static SitePage Privacy { get; } = new("privacy", new Dictionary<string, string> { ["de"] = "datenschutz/", ["en"] = "privacy/" });

    public static IReadOnlyList<SitePage> All => [Home, LegalNotice, Privacy];

    /// <summary>The page's folder relative to the site's root: "", "impressum/", "en/", "en/legal-notice/".</summary>
    public string Path(Language language) => language.PagePath + Folders[language.Code];

    /// <summary>The way back from the page to the site's root: "", "../" or "../../".</summary>
    public string RootPath(Language language) =>
        string.Concat(Path(language).Split('/', StringSplitOptions.RemoveEmptyEntries).Select(_ => "../"));

    /// <summary>The address of a page, relative to this page in <paramref name="from"/>: "../en/privacy/", or "./" for the page itself.</summary>
    public string RelativeUrl(Language from, SitePage target, Language language)
    {
        if (target == this && language == from)
        {
            return "./";
        }

        var path = RootPath(from) + target.Path(language);
        return path.Length == 0 ? "./" : path;
    }
}
