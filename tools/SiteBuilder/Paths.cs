namespace GoekeSchwarz.SiteBuilder;

internal static class Paths
{
    /// <summary>The folder with GoekeSchwarz.slnx: the working folder or one of its parents.</summary>
    public static string RepositoryRoot()
    {
        for (var folder = new DirectoryInfo(Directory.GetCurrentDirectory()); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "GoekeSchwarz.slnx")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException("Run this from inside the repository (GoekeSchwarz.slnx not found).");
    }

    /// <summary>The output folder is emptied first, so it must not be the repository, one of its parents, or hold its files.</summary>
    public static void CheckOutputFolder(string root, string output)
    {
        output = Path.TrimEndingDirectorySeparator(output);
        var parentOfRepository = (root + Path.DirectorySeparatorChar).StartsWith(output + Path.DirectorySeparatorChar, StringComparison.Ordinal);
        var holdsRepositoryFiles = Directory.Exists(output) && (File.Exists(Path.Combine(output, "GoekeSchwarz.slnx")) || Directory.Exists(Path.Combine(output, ".git")));
        if (parentOfRepository || holdsRepositoryFiles)
        {
            throw new InvalidOperationException($"{output} would be emptied but holds the repository's files. Choose another folder, such as publish.");
        }
    }

    /// <summary>Copies a folder, except the listed files (paths relative to it).</summary>
    public static void Copy(string from, string to, string[] skip)
    {
        Directory.CreateDirectory(to);
        foreach (var directory in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
        {
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, directory)));
        }

        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(from, file);
            if (!skip.Contains(relative))
            {
                File.Copy(file, Path.Combine(to, relative));
            }
        }
    }
}
