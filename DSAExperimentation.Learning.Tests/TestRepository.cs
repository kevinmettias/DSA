namespace DSAExperimentation.Learning.Tests;

// The concepts' authored Markdown lives beside their source rather than in the build output, so the
// tests need the repository root: the nearest ancestor of the test's output folder holding
// ARCHITECTURE.md, found through the learning program's one root rule.
internal static class TestRepository
{
    internal static string Root() => Repository.Root();

    internal static string FolderOf(string project) => Path.Combine(Root(), project);
}
