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

    private static readonly Lazy<LegalData> legal = new(() => Load("legal.json", SiteDataContext.Default.LegalData, legal => legal.Validate()));

    private static readonly Lazy<SeoData> seo = new(() => Load("seo.json", SiteDataContext.Default.SeoData, seo => seo.Validate()));

    public static TeamData Team => team.Value;

    public static SeoData Seo => seo.Value;

    public static ContactData Contact => contact.Value;

    public static ImagesData Images => images.Value;

    public static LegalData Legal => legal.Value;

    /// <summary>Loads and checks all files now. The app calls it at startup, so a mistake shows at once and not on first render of a section.</summary>
    public static void Validate() => _ = (Team, Contact, Images, Legal, Seo);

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

    /// <summary>The phone number as written for readers abroad: "02181 659320" becomes "+49 2181 659320".</summary>
    public string InternationalPhoneDisplay => "+49 " + Phone.TrimStart('0', ' ');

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

/// <summary>What search results and link previews show for a page.</summary>
/// <param name="Title">Title of the page, shown in search results and the browser tab.</param>
/// <param name="Description">Text under the title in search results and link previews.</param>
public sealed record PageSeo(LocalizedText Title, LocalizedText Description)
{
    internal void Validate(string what)
    {
        SiteDataChecks.Required(Title, $"{what}title");
        SiteDataChecks.Required(Description, $"{what}description");
        Title.Validate($"{what}title");
        Description.Validate($"{what}description");

        // Search engines cut longer texts off.
        foreach (var language in Language.All)
        {
            if (Title.For(language).Length > 70)
            {
                throw new InvalidOperationException($"{what}title ({language.Code}) has {Title.For(language).Length} characters; search results show about 60");
            }

            if (Description.For(language).Length > 160)
            {
                throw new InvalidOperationException($"{what}description ({language.Code}) has {Description.For(language).Length} characters; search results show about 155");
            }
        }
    }
}

/// <param name="Title">Title of the home page, shown in search results and the browser tab.</param>
/// <param name="Description">Text under the title in search results and link previews.</param>
/// <param name="ShareImageAlt">Description of the picture in link previews (wwwroot/images/share.png).</param>
/// <param name="LegalNotice">Title and description of the Impressum.</param>
/// <param name="Privacy">Title and description of the privacy policy.</param>
public sealed record SeoData(
    LocalizedText Title,
    LocalizedText Description,
    LocalizedText ShareImageAlt,
    PageSeo LegalNotice,
    PageSeo Privacy,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    /// <summary>Title and description of a page.</summary>
    public PageSeo For(SitePage page) =>
        page == SitePage.LegalNotice ? LegalNotice : page == SitePage.Privacy ? Privacy : new PageSeo(Title, Description);

    internal void Validate()
    {
        new PageSeo(Title, Description).Validate("");
        SiteDataChecks.Required(ShareImageAlt, "shareImageAlt");
        ShareImageAlt.Validate("shareImageAlt");
        SiteDataChecks.Required(LegalNotice, "legalNotice");
        SiteDataChecks.Required(Privacy, "privacy");
        LegalNotice.Validate("legalNotice, ");
        Privacy.Validate("privacy, ");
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

/// <summary>The chamber the company belongs to (Impressum, § 5 (1) 6 DDG).</summary>
public sealed record Chamber(string Name, string Address, string Website);

/// <summary>A person or office to contact, such as the data protection officer.</summary>
public sealed record ContactPerson(string Name, string Email);

/// <summary>
/// The facts of the Impressum and the privacy policy that the company has to supply or confirm. A missing value
/// (<c>null</c>) or a name in <see cref="Unconfirmed"/> is an open point: the page marks it, and a production build
/// refuses to run while any is open.
/// </summary>
/// <param name="ManagingDirectors">Authorised representatives, as registered.</param>
/// <param name="RegisterCourt">Such as "Amtsgericht Mönchengladbach".</param>
/// <param name="RegisterNumber">Such as "HRB 12345".</param>
/// <param name="VatId">Umsatzsteuer-Identifikationsnummer, such as "DE123456789".</param>
/// <param name="EconomicId">Wirtschafts-Identifikationsnummer, only if the company has no VAT ID.</param>
/// <param name="ProfessionalTitle">Legal professional title, as entered in the Handwerksrolle.</param>
/// <param name="TakesPartInConsumerArbitration">Whether the company takes part in dispute resolution before a consumer arbitration board (§ 36 VSBG).</param>
/// <param name="DataProtectionOfficer">null: none is appointed. Confirm that by removing the name from <see cref="Unconfirmed"/>.</param>
/// <param name="ContactProviders">Who runs e-mail, phone and IT for the company, as the privacy policy names them.</param>
/// <param name="InquiryRetention">How long an inquiry is kept after it is closed, such as { "de": "sechs Monate", "en": "six months" }.</param>
/// <param name="PrivacyUpdated">When the privacy policy was last checked, such as { "de": "Januar 2027", "en": "January 2027" }.</param>
/// <param name="Unconfirmed">Names of the properties above whose value is a guess the company still has to confirm.</param>
public sealed record LegalData(
    IReadOnlyList<string> ManagingDirectors,
    string? RegisterCourt,
    string? RegisterNumber,
    string? VatId,
    string? EconomicId,
    LocalizedText? ProfessionalTitle,
    Chamber? Chamber,
    bool? TakesPartInConsumerArbitration,
    ContactPerson? DataProtectionOfficer,
    LocalizedText? ContactProviders,
    LocalizedText? InquiryRetention,
    LocalizedText? PrivacyUpdated,
    IReadOnlyList<string> Unconfirmed,
    [property: JsonPropertyName("_comment")] string? Comment = null)
{
    /// <summary>The names of the properties the company can be asked about.</summary>
    public static readonly IReadOnlyList<string> Facts =
    [
        "managingDirectors", "registerCourt", "registerNumber", "vatId", "professionalTitle", "chamber",
        "takesPartInConsumerArbitration", "dataProtectionOfficer", "contactProviders", "inquiryRetention", "privacyUpdated",
    ];

    /// <summary>A value that is still missing: the page shows "fehlt noch" in its place.</summary>
    public bool IsMissing(string fact) => fact switch
    {
        "managingDirectors" => ManagingDirectors.Count == 0,
        "registerCourt" => RegisterCourt is null,
        "registerNumber" => RegisterNumber is null,
        "vatId" => VatId is null && EconomicId is null,
        "professionalTitle" => ProfessionalTitle is null,
        "chamber" => Chamber is null,
        "takesPartInConsumerArbitration" => TakesPartInConsumerArbitration is null,
        "dataProtectionOfficer" => false,
        "contactProviders" => ContactProviders is null,
        "inquiryRetention" => InquiryRetention is null,
        "privacyUpdated" => PrivacyUpdated is null,
        _ => throw new ArgumentException($"\"{fact}\" is not a fact of legal.json", nameof(fact)),
    };

    /// <summary>A value that is there but not confirmed: the page shows "bitte prüfen" beside it.</summary>
    public bool NeedsCheck(string fact) => !IsMissing(fact) && Unconfirmed.Contains(fact);

    /// <summary>Everything the company still has to supply or confirm, for the message of a production build.</summary>
    public IEnumerable<string> OpenPoints =>
        Facts.Where(IsMissing).Select(fact => $"{fact} (missing)").Concat(Facts.Where(NeedsCheck).Select(fact => $"{fact} (unconfirmed)"));

    internal void Validate()
    {
        SiteDataChecks.Required(ManagingDirectors, "managingDirectors");
        SiteDataChecks.Required(Unconfirmed, "unconfirmed");

        // Not known yet is null (or an empty list): an empty text would count as supplied, pass the production check
        // and leave a gap on the page.
        if (ManagingDirectors.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException("managingDirectors: a name is empty");
        }

        foreach (var (value, name) in new[] { (RegisterCourt, "registerCourt"), (RegisterNumber, "registerNumber"), (VatId, "vatId"), (EconomicId, "economicId") })
        {
            if (value is not null && string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"{name} is empty: write null while it is not known");
            }
        }

        ProfessionalTitle?.Validate("professionalTitle");
        ContactProviders?.Validate("contactProviders");
        InquiryRetention?.Validate("inquiryRetention");
        PrivacyUpdated?.Validate("privacyUpdated");
        var unknown = Unconfirmed.FirstOrDefault(fact => !Facts.Contains(fact));
        if (unknown is not null)
        {
            throw new InvalidOperationException($"unconfirmed: \"{unknown}\" is not one of {string.Join(", ", Facts)}");
        }

        if (Chamber is not null && (string.IsNullOrWhiteSpace(Chamber.Name) || string.IsNullOrWhiteSpace(Chamber.Address)
            || !Uri.TryCreate(Chamber.Website, UriKind.Absolute, out var website) || website.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("chamber needs a name, an address and a website (a complete https:// address)");
        }

        // The page says the company does not take part. Taking part means naming the arbitration board (§ 36 (1) 2 VSBG).
        if (TakesPartInConsumerArbitration is true)
        {
            throw new InvalidOperationException("takesPartInConsumerArbitration: true needs the name and address of the arbitration board on the page: add them to Components/LegalNoticeText.razor and remove this check");
        }

        if (DataProtectionOfficer is not null && (string.IsNullOrWhiteSpace(DataProtectionOfficer.Name) || !DataProtectionOfficer.Email.Contains('@')))
        {
            throw new InvalidOperationException("dataProtectionOfficer needs a name and an e-mail address");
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
[JsonSerializable(typeof(LegalData))]
internal sealed partial class SiteDataContext : JsonSerializerContext;
