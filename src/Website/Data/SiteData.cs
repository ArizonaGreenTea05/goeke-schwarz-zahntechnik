using System.Text.Json;
using System.Text.Json.Serialization;
using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.Website.Data;

/// <summary>
/// The content that changes without the website changing: the team, the contact data and the photos. It is
/// written in the JSON files next to this class, which are compiled into the app. To change something, edit
/// the file and deploy again. A mistake (a missing text, a misspelled name) is reported with a message that
/// names the file: by the tests in <c>src/Website.Tests</c>, which the build workflow runs before it publishes,
/// and, as the last safety net, by the app itself when it starts.
/// </summary>
public static class SiteData
{
    // Lazy, so that a mistake in a file is reported as itself, not wrapped in a TypeInitializationException.
    private static readonly Lazy<TeamData> team = new(() => Load("team.json", SiteDataContext.Default.TeamData, team => team.Validate()));
    private static readonly Lazy<ContactData> contact = new(() => Load("contact.json", SiteDataContext.Default.ContactData, contact => contact.Validate()));
    private static readonly Lazy<ImagesData> images = new(() => Load("images.json", SiteDataContext.Default.ImagesData, images => images.Validate()));

    private static readonly Lazy<SeoData> seo = new(() => Load("seo.json", SiteDataContext.Default.SeoData, seo => seo.Validate()));

    public static TeamData Team => team.Value;

    public static SeoData Seo => seo.Value;

    public static ContactData Contact => contact.Value;

    public static ImagesData Images => images.Value;

    /// <summary>Loads and checks all files now. The app calls it at startup, so a mistake shows at once and not on first render of a section.</summary>
    public static void Validate() => _ = (Team, Contact, Images);

    private static T Load<T>(string file, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> type, Action<T> validate)
    {
        try
        {
            using var stream = typeof(SiteData).Assembly.GetManifestResourceStream($"data/{file}")
                ?? throw new InvalidOperationException("the file is not part of the app");
            var data = JsonSerializer.Deserialize(stream, type) ?? throw new InvalidOperationException("the file is empty");
            validate(data);
            return data;
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
        {
            throw new InvalidOperationException($"Data/{file}: {exception.Message}", exception);
        }
    }
}

/// <summary>A text in every language: <c>{ "de": "…", "en": "…" }</c>.</summary>
[JsonConverter(typeof(LocalizedTextConverter))]
public sealed record LocalizedText(IReadOnlyDictionary<string, string> Values)
{
    public string For(Language language) => Values[language.Code];

    internal void Validate(string what)
    {
        foreach (var language in Language.All)
        {
            if (string.IsNullOrWhiteSpace(Values.GetValueOrDefault(language.Code)))
            {
                throw new InvalidOperationException($"{what}: the text for \"{language.Code}\" is missing");
            }
        }

        var unknown = Values.Keys.FirstOrDefault(code => Language.All.All(language => language.Code != code));
        if (unknown is not null)
        {
            throw new InvalidOperationException($"{what}: \"{unknown}\" is not a language of the website");
        }
    }
}

internal sealed class LocalizedTextConverter : JsonConverter<LocalizedText>
{
    public override LocalizedText Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("a text needs one entry per language, such as { \"de\": \"…\", \"en\": \"…\" }");
        }

        var values = new Dictionary<string, string>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            var code = reader.GetString()!;
            reader.Read();
            values[code] = reader.TokenType == JsonTokenType.String ? reader.GetString()! : throw new JsonException($"the text for \"{code}\" must be a string");
        }

        return new LocalizedText(values);
    }

    public override void Write(Utf8JsonWriter writer, LocalizedText value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        foreach (var (code, text) in value.Values)
        {
            writer.WriteString(code, text);
        }

        writer.WriteEndObject();
    }
}

/// <summary>A team member. Without a <paramref name="Portrait"/> the website shows their initials.</summary>
/// <param name="Portrait">Square photo, path relative to wwwroot without a leading slash.</param>
public sealed record Person(
    string Name,
    string? Portrait = null,
    LocalizedText? Role = null,
    LocalizedText? Qualification = null,
    LocalizedText? Biography = null)
{
    internal void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new InvalidOperationException("a person has no name");
        }

        Role?.Validate($"{Name}, role");
        Qualification?.Validate($"{Name}, qualification");
        Biography?.Validate($"{Name}, biography");
        SiteDataChecks.RelativePath(Portrait, $"{Name}, portrait");
    }
}

/// <param name="Leadership">The managing directors and the founder, with biography.</param>
/// <param name="Staff">Everyone else.</param>
public sealed record TeamData(
    IReadOnlyList<Person> Leadership,
    IReadOnlyList<Person> Staff,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    internal void Validate()
    {
        SiteDataChecks.Required(Leadership, "leadership");
        SiteDataChecks.Required(Staff, "staff");
        foreach (var person in Leadership.Concat(Staff))
        {
            person.Validate();
        }
    }
}

/// <summary>Opening hours of one or more days, such as Monday to Thursday 8:00 to 18:30.</summary>
/// <param name="From">"H:mm", for example "8:00".</param>
/// <param name="To">"H:mm", for example "18:30".</param>
public sealed record OpeningHours(IReadOnlyList<DayOfWeek> Days, string From, string To)
{
    public TimeOnly Opens => TimeOnly.ParseExact(From, "H:mm", null);

    public TimeOnly Closes => TimeOnly.ParseExact(To, "H:mm", null);

    internal void Validate()
    {
        SiteDataChecks.Required(From, "office hours, from");
        SiteDataChecks.Required(To, "office hours, to");
        if (Days is null || Days.Count == 0 || Days.Distinct().Count() != Days.Count)
        {
            throw new InvalidOperationException("office hours need at least one day, and no day twice");
        }

        if (Closes <= Opens)
        {
            throw new InvalidOperationException($"office hours {From} to {To} end before they begin");
        }
    }
}

/// <summary>E-mail addresses for one purpose.</summary>
public sealed record EmailGroup(LocalizedText Purpose, IReadOnlyList<string> Addresses);

/// <param name="Phone">As shown, with area code: "02181 659320".</param>
/// <param name="Fax">As shown, with area code.</param>
/// <param name="FaxNeedsCheck">Shows a "please check" note beside the fax number until the owners confirmed it.</param>
public sealed record ContactData(
    string Company,
    string Street,
    string PostalCode,
    string City,
    string Phone,
    string Fax,
    bool FaxNeedsCheck,
    IReadOnlyList<OpeningHours> OfficeHours,
    IReadOnlyList<EmailGroup> Emails,
    IReadOnlyList<string>? SameAs = null,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    /// <summary>The address search engines may show for the company: the first e-mail address in the file.</summary>
    public string PublicEmail => Emails[0].Addresses[0];

    /// <summary>The phone number as a <c>tel:</c> address: "02181 659320" becomes "tel:+492181659320".</summary>
    public string PhoneLink => $"tel:{InternationalPhone}";

    /// <summary>"+492181659320" (Germany).</summary>
    public string InternationalPhone => SiteDataChecks.InternationalPhone(Phone);

    /// <summary>A map search for the address.</summary>
    public string MapLink => "https://www.openstreetmap.org/search?query=" + Uri.EscapeDataString($"{Street}, {PostalCode} {City}");

    internal void Validate()
    {
        SiteDataChecks.Required(Company, "company");
        SiteDataChecks.Required(Street, "street");
        SiteDataChecks.Required(PostalCode, "postalCode");
        SiteDataChecks.Required(City, "city");
        SiteDataChecks.Required(Phone, "phone");
        SiteDataChecks.Required(Fax, "fax");
        SiteDataChecks.GermanNumber(Phone, "phone");
        SiteDataChecks.GermanNumber(Fax, "fax");
        SiteDataChecks.Required(OfficeHours, "officeHours");
        SiteDataChecks.Required(Emails, "emails");
        if (Emails.Count == 0)
        {
            throw new InvalidOperationException("at least one e-mail address is needed");
        }

        foreach (var address in SameAs ?? [])
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException($"sameAs: \"{address}\" must be a complete https:// address");
            }
        }

        foreach (var hours in OfficeHours)
        {
            hours.Validate();
        }

        foreach (var group in Emails)
        {
            SiteDataChecks.Required(group.Purpose, "e-mail purpose");
            group.Purpose.Validate("e-mail purpose");
            if (group.Addresses is null || group.Addresses.Count == 0)
            {
                throw new InvalidOperationException("an e-mail purpose without an address");
            }
        }
    }
}

/// <param name="Title">Title of the page, shown in search results and the browser tab.</param>
/// <param name="Description">Text under the title in search results and link previews.</param>
/// <param name="ShareImageAlt">Description of the picture in link previews (wwwroot/images/share.png).</param>
public sealed record SeoData(
    LocalizedText Title,
    LocalizedText Description,
    LocalizedText ShareImageAlt,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    internal void Validate()
    {
        SiteDataChecks.Required(Title, "title");
        SiteDataChecks.Required(Description, "description");
        SiteDataChecks.Required(ShareImageAlt, "shareImageAlt");
        Title.Validate("title");
        Description.Validate("description");
        ShareImageAlt.Validate("shareImageAlt");

        // Search engines cut longer texts off.
        foreach (var language in Language.All)
        {
            if (Title.For(language).Length > 70)
            {
                throw new InvalidOperationException($"title ({language.Code}) has {Title.For(language).Length} characters; search results show about 60");
            }

            if (Description.For(language).Length > 160)
            {
                throw new InvalidOperationException($"description ({language.Code}) has {Description.For(language).Length} characters; search results show about 155");
            }
        }
    }
}

/// <summary>A photo. Until the real one exists, a dummy picture from <c>images/dummy/</c>.</summary>
/// <param name="Path">Relative to wwwroot, without a leading slash.</param>
/// <param name="Alt">What the photo shows, for people who cannot see it. Needed for every real photo that is not decoration.</param>
/// <param name="Width">Width of the file in pixels. Needed for every real photo: the browser reserves the space before it has loaded.</param>
/// <param name="Height">Height of the file in pixels.</param>
public sealed record Photo(string Path, LocalizedText? Alt = null, int? Width = null, int? Height = null)
{
    /// <summary>The folder of the dummy pictures, which carry a "DUMMY" watermark.</summary>
    public const string DummyFolder = "images/dummy/";

    public bool IsDummy => Path.StartsWith(DummyFolder, StringComparison.Ordinal);

    internal void Validate(string what, bool needsAlt)
    {
        SiteDataChecks.Required(Path, $"{what}, path");
        SiteDataChecks.RelativePath(Path, what);
        Alt?.Validate($"{what}, alt");
        if (IsDummy)
        {
            return;
        }

        if (needsAlt && Alt is null)
        {
            throw new InvalidOperationException($"{what}: \"{Path}\" needs an \"alt\" text in every language that says what the photo shows");
        }

        if (Width is not > 0 || Height is not > 0)
        {
            throw new InvalidOperationException($"{what}: \"{Path}\" needs \"width\" and \"height\", the size of the file in pixels");
        }
    }
}

/// <param name="Laboratory">Beside the history text.</param>
/// <param name="DigitalManufacturing">Behind the digital manufacturing banner: decoration unless it has an alt text.</param>
/// <param name="MillingMachines">The gallery dialog of the milling machines.</param>
/// <param name="Services">Behind the service cards, one per card in their order: decoration unless they have an alt text.</param>
public sealed record ImagesData(
    Photo Laboratory,
    Photo DigitalManufacturing,
    IReadOnlyList<Photo> MillingMachines,
    IReadOnlyList<Photo> Services,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    /// <summary>One photo per service card; the website has this many cards.</summary>
    public const int ServiceCount = 6;

    /// <summary>Every photo in the file.</summary>
    public IEnumerable<Photo> All => new[] { Laboratory, DigitalManufacturing }.Concat(MillingMachines).Concat(Services);

    internal void Validate()
    {
        SiteDataChecks.Required(Laboratory, "laboratory");
        SiteDataChecks.Required(DigitalManufacturing, "digitalManufacturing");
        SiteDataChecks.Required(MillingMachines, "millingMachines");
        SiteDataChecks.Required(Services, "services");
        Laboratory.Validate("laboratory", needsAlt: true);
        DigitalManufacturing.Validate("digitalManufacturing", needsAlt: false);
        for (var index = 0; index < MillingMachines.Count; index++)
        {
            SiteDataChecks.Required(MillingMachines[index], $"millingMachines {index + 1}");
            MillingMachines[index].Validate($"millingMachines {index + 1}", needsAlt: true);
        }

        for (var index = 0; index < Services.Count; index++)
        {
            SiteDataChecks.Required(Services[index], $"services {index + 1}");
            Services[index].Validate($"services {index + 1}", needsAlt: false);
        }

        if (Services.Count != ServiceCount)
        {
            throw new InvalidOperationException($"services needs {ServiceCount} photos, one per service card, not {Services.Count}");
        }
    }
}

internal static class SiteDataChecks
{
    /// <summary>A property the JSON file has to contain: the serializer leaves a missing one null.</summary>
    public static void Required(object? value, string name)
    {
        if (value is null or "")
        {
            throw new InvalidOperationException($"\"{name}\" is missing");
        }
    }

    /// <summary>"+49" and the number without the leading 0 and without spaces, for a <c>tel:</c> link.</summary>
    public static string InternationalPhone(string number) => "+49" + number.Replace(" ", "")[1..];

    /// <summary>
    /// A German number as it is shown: a 0, the area code, then the number, with single spaces allowed, such as
    /// "02181 659320". Writing "+49 2181 …" or "(0)" would give a wrong <c>tel:</c> link.
    /// </summary>
    public static void GermanNumber(string number, string what)
    {
        var digits = number.Replace(" ", "");
        var wellFormed = digits.Length >= 6
            && digits.All(char.IsAsciiDigit)
            && digits[0] == '0'
            && digits[1] != '0'
            && !number.Contains("  ")
            && number == number.Trim();
        if (!wellFormed)
        {
            throw new InvalidOperationException($"{what}: \"{number}\" must be a German number with area code, digits and single spaces only, such as \"02181 659320\" (no \"+49\", no brackets)");
        }
    }

    /// <summary>Every path is relative without a leading slash, so the site works in any folder.</summary>
    public static void RelativePath(string? path, string what)
    {
        if (path is not null && (path.Length == 0 || path.StartsWith('/') || path.Contains("://")))
        {
            throw new InvalidOperationException($"{what}: \"{path}\" must be a path relative to wwwroot, without a leading slash");
        }
    }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    UseStringEnumConverter = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    RespectNullableAnnotations = true)]
[JsonSerializable(typeof(TeamData))]
[JsonSerializable(typeof(ContactData))]
[JsonSerializable(typeof(ImagesData))]
[JsonSerializable(typeof(SeoData))]
internal sealed partial class SiteDataContext : JsonSerializerContext;
