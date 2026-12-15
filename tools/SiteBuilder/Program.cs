using System.Diagnostics;
using GoekeSchwarz.SiteBuilder;

// dotnet run --project tools/SiteBuilder -c Release -- <output folder> [--index]
var index = args.Contains("--index");
if (args.Where(argument => argument != "--index").ToArray() is not [var output])
{
    Console.Error.WriteLine("Usage: dotnet run --project tools/SiteBuilder -c Release -- <output folder> [--index]");
    Console.Error.WriteLine("  --index  production build: search engines may list the site (without it the pages say noindex)");
    return 2;
}

try
{
    var root = Paths.RepositoryRoot();
    var outputFolder = Path.GetFullPath(output);
    Paths.CheckOutputFolder(root, outputFolder);

    // The published site, as `dotnet publish` makes it.
    var published = Path.Combine(Path.GetTempPath(), "goeke-schwarz-publish-" + Guid.NewGuid().ToString("N"));
    try
    {
        Publish(root, published);

        if (Directory.Exists(outputFolder))
        {
            Directory.Delete(outputFolder, recursive: true);
        }

        Paths.Copy(Path.Combine(published, "wwwroot"), outputFolder);
    }
    finally
    {
        if (Directory.Exists(published))
        {
            Directory.Delete(published, recursive: true);
        }
    }

    await new SiteBuild(outputFolder, new SiteOptions(AllowIndexing: index)).RunAsync();
    Console.WriteLine($"The website is in {outputFolder}");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"error: {exception.Message}");
    return 1;
}

static void Publish(string root, string folder)
{
    var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
    var start = new ProcessStartInfo(dotnet) { WorkingDirectory = root };
    foreach (var argument in new[] { "publish", Path.Combine("src", "Website"), "-c", "Release", "-o", folder, "--nologo" })
    {
        start.ArgumentList.Add(argument);
    }

    using var process = Process.Start(start) ?? throw new InvalidOperationException("dotnet publish did not start");
    process.WaitForExit();
    if (process.ExitCode != 0)
    {
        throw new InvalidOperationException($"dotnet publish failed (exit code {process.ExitCode})");
    }
}
