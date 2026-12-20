using Microsoft.AspNetCore.Components;

namespace GoekeSchwarz.Website.Localization;

/// <summary>
/// Base of every component that shows texts: receiving the language makes it render again after a switch.
/// </summary>
public abstract class LocalizedComponent : ComponentBase
{
    [CascadingParameter] protected Language Current { get; set; } = null!;

    /// <summary>The page being rendered: the home page, or a legal page of the published site.</summary>
    [CascadingParameter] protected SitePage Page { get; set; } = SitePage.Home;

    /// <summary>The way from the page to the site's root: "../" on the English page, which is in a subfolder.</summary>
    [CascadingParameter(Name = "RootPath")] private string RootPath { get; set; } = "";

    /// <summary>True while developing, when the app runs in the browser. False in the pages the SiteBuilder publishes.</summary>
    [CascadingParameter(Name = "Interactive")] protected bool Interactive { get; set; }

    /// <summary>The address of a file in wwwroot (an image), as the current page needs it: all addresses are relative.</summary>
    protected string Asset(string path) => RootPath + path;

    /// <summary>The address of a section of the home page, such as "#team" on the home page and "../#team" on the Impressum.</summary>
    protected string HomeLink(string section) => (Page == SitePage.Home ? "" : Page.RelativeUrl(Current, SitePage.Home, Current)) + "#" + section;

    /// <summary>The address of another page in the current language, relative to this page.</summary>
    protected string PageLink(SitePage target) => Page.RelativeUrl(Current, target, Current);

    /// <summary>The alternative text of a photo in the current language; for a dummy picture, <paramref name="dummy"/>.</summary>
    protected string Alt(Data.Photo photo, string dummy) => photo.IsDummy || photo.Alt is null ? dummy : photo.Alt.For(Current);
}
