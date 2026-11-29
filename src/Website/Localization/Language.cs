using System.Globalization;

namespace GoekeSchwarz.Website.Localization;

/// <summary>
/// A language of the page. Its texts are in Texts.resx (German) or Texts.&lt;code&gt;.resx.
/// </summary>
/// <param name="Code">Value of the lang attribute, and the culture that selects the texts.</param>
/// <param name="Name">Name of the language, in that language.</param>
public sealed record Language(string Code, string Name)
{
    public static Language German { get; } = new("de", "Deutsch");

    public static Language English { get; } = new("en", "English");

    public static IReadOnlyList<Language> All => [German, English];

    /// <summary>The language with this code; German for an unknown one.</summary>
    public static Language For(string? code) => All.FirstOrDefault(language => language.Code == code) ?? German;

    public CultureInfo Culture => CultureInfo.GetCultureInfo(Code);
}
