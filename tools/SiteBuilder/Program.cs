using GoekeSchwarz.SiteBuilder;

const string usage = """
    Usage: dotnet run --project tools/SiteBuilder -c Release -- <output folder> [options]
      --site-url <address>  where the site will be, such as https://example.com/ (also a folder: https://example.com/pr/7/).
                            Needed for the addresses search engines require to be absolute (hreflang, canonical, sitemap).
      --index               production build: search engines may list the site (without it the pages say noindex)
    """;

string? output = null;
string? siteUrl = null;
var index = false;
for (var position = 0; position < args.Length; position++)
{
    switch (args[position])
    {
        case "--index":
            index = true;
            break;
        case "--site-url" when position + 1 < args.Length:
            siteUrl = args[++position];
            break;
        case var option when option.StartsWith("--") || output is not null:
            Console.Error.WriteLine($"Unknown or misplaced argument: {option}\n{usage}");
            return 2;
        case var folder:
            output = folder;
            break;
    }
}

if (output is null)
{
    Console.Error.WriteLine(usage);
    return 2;
}

try
{
    var root = Paths.RepositoryRoot();
    var outputFolder = Path.GetFullPath(output);
    Paths.CheckOutputFolder(root, outputFolder);

    var options = new SiteOptions(AllowIndexing: index, SiteUrl: siteUrl is null ? null : SiteOptions.ParseSiteUrl(siteUrl));
    await new SiteBuild(root, outputFolder, options).RunAsync();
    Console.WriteLine($"The website is in {outputFolder}");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"error: {exception.Message}");
    return 1;
}
