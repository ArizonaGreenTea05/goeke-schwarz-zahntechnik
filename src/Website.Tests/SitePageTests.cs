using GoekeSchwarz.Website.Data;
using GoekeSchwarz.Website.Localization;

namespace GoekeSchwarz.Website.Tests;

public class SitePageTests
{
    [Fact]
    public void Pages_have_their_address_in_each_language()
    {
        Assert.Equal("impressum/", SitePage.LegalNotice.Path(Language.German));
        Assert.Equal("en/legal-notice/", SitePage.LegalNotice.Path(Language.English));
        Assert.Equal("../../", SitePage.Privacy.RootPath(Language.English));
        Assert.Equal("", SitePage.Home.RootPath(Language.German));
    }

    [Theory]
    [InlineData("legal-notice", "en", "home", "en", "../../en/")]
    [InlineData("legal-notice", "en", "legal-notice", "de", "../../impressum/")]
    [InlineData("privacy", "de", "home", "de", "../")]
    [InlineData("home", "de", "privacy", "en", "en/privacy/")]
    [InlineData("home", "en", "home", "de", "../")]
    [InlineData("privacy", "de", "privacy", "de", "./")]
    public void Links_between_pages_are_relative(string from, string fromLanguage, string to, string toLanguage, string expected)
    {
        var page = SitePage.All.Single(page => page.Key == from);
        var target = SitePage.All.Single(page => page.Key == to);
        Assert.Equal(expected, page.RelativeUrl(Language.For(fromLanguage), target, Language.For(toLanguage)));
    }

    [Fact]
    public void Every_page_has_a_folder_in_every_language() =>
        Assert.All(SitePage.All, page => Assert.All(Language.All, language => Assert.True(page.Folders.ContainsKey(language.Code), $"{page.Key}: no folder for {language.Code}")));

    [Fact]
    public void Legal_file_is_valid() => SiteData.Legal.Validate();

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Empty_legal_values_are_rejected(string empty)
    {
        Assert.Throws<InvalidOperationException>(() => (SiteData.Legal with { RegisterNumber = empty }).Validate());
        Assert.Throws<InvalidOperationException>(() => (SiteData.Legal with { ManagingDirectors = ["Kathrin Goeke", empty] }).Validate());
    }

    [Fact]
    public void Open_legal_points_are_missing_values_and_unconfirmed_names()
    {
        var legal = SiteData.Legal with { RegisterNumber = null, VatId = "DE123456789", Unconfirmed = ["chamber"] };
        Assert.True(legal.IsMissing("registerNumber"));
        Assert.False(legal.IsMissing("vatId"));
        Assert.True(legal.NeedsCheck("chamber"));
        Assert.Contains("registerNumber (missing)", legal.OpenPoints);
        Assert.Contains("chamber (unconfirmed)", legal.OpenPoints);
        Assert.DoesNotContain("vatId (missing)", legal.OpenPoints);
    }

    [Fact]
    public void Unknown_unconfirmed_names_are_rejected() =>
        Assert.Throws<InvalidOperationException>(() => (SiteData.Legal with { Unconfirmed = ["fax"] }).Validate());
}
