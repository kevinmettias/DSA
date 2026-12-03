namespace DSAExperimentation.Learning.Tests;

// The concepts' authored Markdown lives beside their source rather than in the build output, so the
// tests need the repository root: the nearest ancestor of the test's output folder holding
// ARCHITECTURE.md.
internal static class TestRepository
{
    internal static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var marker = Path.Combine(directory.FullName, "ARCHITECTURE.md");

            if (File.Exists(marker))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            "No ancestor of the test output directory holds ARCHITECTURE.md, so the repository root is unknown.");
    }

    internal static string FolderOf(string project) => Path.Combine(Root(), project);
}
