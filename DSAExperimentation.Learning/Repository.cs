namespace DSAExperimentation.Learning;

// The learning program reads and writes the repository it lives in - the authored Markdown beside a
// concept, the benchmark baseline table and the generated index - so it needs the repository root,
// found as the nearest ancestor of the program's own output folder holding ARCHITECTURE.md. The
// tests find the same root through this one rule rather than a second walk of their own.
internal static class Repository
{
    private const string Marker = "ARCHITECTURE.md";

    private const string RootNotFoundMessage =
        "No ancestor of the learning program's output directory holds ARCHITECTURE.md, so the repository root is unknown.";

    internal static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var marker = Path.Combine(directory.FullName, Marker);

            if (File.Exists(marker))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(RootNotFoundMessage);
    }

    internal static string ProjectPath(string project) => Path.Combine(Root(), project);
}
