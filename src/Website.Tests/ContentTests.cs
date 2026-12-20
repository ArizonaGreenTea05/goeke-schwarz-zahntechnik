using GoekeSchwarz.Website.Data;

namespace GoekeSchwarz.Website.Tests;

/// <summary>
/// Checks the content files in <c>src/Website/Data</c> the way an editor needs it: a typo fails here, in the build
/// workflow, and not on the live site.
/// </summary>
public class ContentTests
{
    [Fact]
    public void Team_file_is_valid() => Assert.NotEmpty(SiteData.Team.Leadership);

    [Fact]
    public void Contact_file_is_valid() => Assert.StartsWith("tel:+49", SiteData.Contact.PhoneLink);

    [Fact]
    public void Images_file_is_valid() => Assert.Equal(ImagesData.ServiceCount, SiteData.Images.Services.Count);

    [Fact]
    public void Every_photo_exists_in_wwwroot()
    {
        var wwwroot = Path.Combine(FindWebsiteFolder(), "wwwroot");
        var paths = SiteData.Images.All.Select(photo => photo.Path)
            .Concat(SiteData.Team.Leadership.Concat(SiteData.Team.Staff).Select(person => person.Portrait))
            .Where(path => path is not null)
            .Distinct();

        var missing = paths.Where(path => !File.Exists(Path.Combine(wwwroot, path!))).ToList();

        Assert.True(missing.Count == 0, $"Not in src/Website/wwwroot: {string.Join(", ", missing)}");
    }

    [Fact]
    public void Every_real_photo_has_the_size_of_its_file()
    {
        var wwwroot = Path.Combine(FindWebsiteFolder(), "wwwroot");
        var wrong = new List<string>();
        foreach (var photo in SiteData.Images.All.Where(photo => !photo.IsDummy).DistinctBy(photo => photo.Path))
        {
            var path = Path.Combine(wwwroot, photo.Path);
            if (File.Exists(path) && ImageSize.Read(path) is var (width, height) && (width, height) != (photo.Width, photo.Height))
            {
                wrong.Add($"{photo.Path} is {width} x {height}, not {photo.Width} x {photo.Height}");
            }
        }

        Assert.True(wrong.Count == 0, $"Wrong width or height in Data/images.json: {string.Join("; ", wrong)}");
    }

    [Theory]
    [InlineData("images/team/kathrin-goeke.jpg", 480, 480)]
    [InlineData("images/share.png", 1200, 630)]
    public void Image_sizes_are_read_from_the_file(string path, int width, int height) =>
        Assert.Equal((width, height), ImageSize.Read(Path.Combine(FindWebsiteFolder(), "wwwroot", path)));

    [Fact]
    public void A_real_photo_needs_alt_text_and_size()
    {
        var alt = new LocalizedText(new Dictionary<string, string> { ["de"] = "Labor", ["en"] = "Laboratory" });
        Assert.Contains("alt", Assert.Throws<InvalidOperationException>(() => new Photo("images/labor.webp", Width: 4, Height: 3).Validate("laboratory", needsAlt: true)).Message);
        Assert.Contains("width", Assert.Throws<InvalidOperationException>(() => new Photo("images/labor.webp", alt).Validate("laboratory", needsAlt: true)).Message);
        new Photo("images/labor.webp", Width: 4, Height: 3).Validate("services", needsAlt: false);
        new Photo(Photo.DummyFolder + "foto.svg").Validate("laboratory", needsAlt: true);
    }

    [Theory]
    [InlineData("02181 659320", "+492181659320")]
    [InlineData("0 2181 659320", "+492181659320")]
    public void German_numbers_become_international(string number, string expected)
    {
        SiteDataChecks.GermanNumber(number, "phone");
        Assert.Equal(expected, SiteDataChecks.InternationalPhone(number));
    }

    [Theory]
    [InlineData("+49 2181 659320")]
    [InlineData("+49 (0) 2181 659320")]
    [InlineData("(02181) 659320")]
    [InlineData("0049 2181 659320")]
    [InlineData("2181 659320")]
    [InlineData("02181  659320")]
    [InlineData("02181-659320")]
    [InlineData("0218")]
    [InlineData("")]
    public void Malformed_numbers_are_rejected(string number)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => SiteDataChecks.GermanNumber(number, "phone"));
        Assert.Contains("phone", exception.Message);
    }

    private static string FindWebsiteFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var website = Path.Combine(folder.FullName, "Website");
            if (File.Exists(Path.Combine(website, "Website.csproj")))
            {
                return website;
            }
        }

        throw new DirectoryNotFoundException("src/Website was not found above " + AppContext.BaseDirectory);
    }
}
