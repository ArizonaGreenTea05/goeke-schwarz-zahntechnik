namespace GoekeSchwarz.SiteBuilder;

/// <param name="AllowIndexing">A production build. Otherwise every page asks search engines not to list it.</param>
/// <param name="SiteUrl">Absolute address of the site's root, ending with a slash. Without it, the tags that must be absolute are left out.</param>
internal sealed record SiteOptions(bool AllowIndexing, Uri? SiteUrl)
{
    public static Uri ParseSiteUrl(string text)
    {
        if (!Uri.TryCreate(text, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https") || url.Query.Length > 0 || url.Fragment.Length > 0)
        {
            throw new ArgumentException($"--site-url must be an absolute http(s) address without query or fragment, not \"{text}\".");
        }

        return text.EndsWith('/') ? url : new Uri(text + "/");
    }
}
