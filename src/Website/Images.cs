namespace GoekeSchwarz.Website;

/// <summary>
/// Every photo on the page, in one place. Until the real photos exist each one is a dummy picture with a
/// "DUMMY" watermark. To use a real photo, put the file in wwwroot and replace its path here. Paths are
/// relative, without a leading slash: the site must work in any folder (see wwwroot/index.html).
/// </summary>
internal static class Images
{
    private const string Photo = "images/dummy/foto.svg";
    private const string PortraitPhoto = "images/dummy/portrait.svg";

    /// <summary>The photo beside the history text (portrait format).</summary>
    public const string Laboratory = Photo;

    /// <summary>The photo of the digital manufacturing banner (wide; the left side fades out).</summary>
    public const string DigitalManufacturing = Photo;

    /// <summary>One photo per milling machine, in the dialog; the number of entries is the number of machines.</summary>
    public static readonly string[] MillingMachines = [Photo, Photo, Photo];

    /// <summary>One photo per service card, in the order of the cards (the left side fades out).</summary>
    public static readonly string[] Services = [Photo, Photo, Photo, Photo, Photo, Photo];

    /// <summary>The portrait of the three managers (square, shown in a circle). Make it per person once photos exist.</summary>
    public const string Portrait = PortraitPhoto;

    /// <summary>
    /// Portraits of the other team members, by name as written in TeamSection. Everyone not listed here shows
    /// their initials, as they probably will not get a photo. Add a person to show a photo instead.
    /// </summary>
    public static readonly Dictionary<string, string> StaffPortraits = [];
}
