using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The study views' README: the eight modes mapped to their artifacts and every family's path, blind
// list and key linked. Its own class, because it verifies the index page rather than the page set.
public sealed partial class StudyReadmeTests
{
    [Fact]
    public void Render_WritesTheStudyReadme()
    {
        Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.ReadmePath);

        var content = ReadmeContent();

        Assert.All(
            new[]
            {
                "## Modes",
                "Concept study",
                "Specialization study",
                "Comparative study",
                "Guided derivation",
                "Blind problem solving",
                "Standalone reconstruction",
                "(../README.md)",
                "(../Problems/README.md)",
            },
            fragment => Assert.Contains(fragment, content, StringComparison.Ordinal));
    }

    [Fact]
    public void TheStudyReadme_LinksEveryFamilysPathBlindListAndKey()
    {
        var content = ReadmeContent();

        foreach (var definition in FamilySet.All())
        {
            Assert.All(
                new[]
                {
                    StudyPages.PathPagePath(definition.Family),
                    StudyPages.BlindPagePath(definition.Family),
                    StudyPages.BlindKeyPath(definition.Family),
                },
                path => AssertLinksTo(content, path));
        }
    }

    private static string ReadmeContent() => StudyPageSet.At(StudyPages.ReadmePath).Content;

    private static void AssertLinksTo(string content, string path) =>
        Assert.Contains($"({Path.GetFileName(path)})", content, StringComparison.Ordinal);
}
