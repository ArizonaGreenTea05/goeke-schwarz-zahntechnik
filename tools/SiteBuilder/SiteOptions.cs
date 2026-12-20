namespace GoekeSchwarz.SiteBuilder;

/// <param name="AllowIndexing">A production build. Otherwise every page asks search engines not to list it.</param>
/// <param name="SiteUrl">Absolute address of the site's root, ending with a slash. Without it, the tags that must be absolute are left out.</param>
internal sealed record SiteOptions(bool AllowIndexing, Uri? SiteUrl)
{
    /// <summary>
    /// The host GitHub Pages serves the site at, when <see cref="SiteUrl"/> is a domain of its own at its root, such as
    /// https://goeke-schwarz.de/. The builder writes it into a CNAME file: GitHub Pages reads the custom domain from that
    /// file in the gh-pages branch, and a release replaces the branch's content, so without it the domain would be lost.
    /// Not for a github.io address, a folder (the pull request previews) or localhost.
    /// </summary>
    public string? CustomDomain => SiteUrl is { AbsolutePath: "/", IsDefaultPort: true } url
        && !url.IsLoopback
        && url.Host.Contains('.')
        && !url.Host.EndsWith(".github.io", StringComparison.OrdinalIgnoreCase)
            ? url.IdnHost
            : null;

    public static Uri ParseSiteUrl(string text)
    {
        if (!Uri.TryCreate(text, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https") || url.Query.Length > 0 || url.Fragment.Length > 0)
        {
            throw new ArgumentException($"--site-url must be an absolute http(s) address without query or fragment, not \"{text}\".");
        }

        return text.EndsWith('/') ? url : new Uri(text + "/");
    }
}
