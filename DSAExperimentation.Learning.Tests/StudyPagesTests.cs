using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated study pages (ARCHITECTURE 21.7, P1.6): the committed files are regenerated and
// compared, so a stale page fails rather than being trusted; the progress page is exempt because the
// owner's log changes without running a command. The file names are fixed by the family's kebab-case
// element, the same one its definition uses.
public sealed partial class StudyPagesTests
{
    [Fact]
    public void GeneratedStudyPages_MatchTheCode()
    {
        var stale = StudyPageSet.Pages
            .Where(page => page.RelativePath != StudyPages.ProgressPath)
            .Where(page => Normalized(Committed(page.RelativePath)) != Normalized(page.Content))
            .Select(page => page.RelativePath)
            .ToList();

        Assert.True(
            stale.Count == 0,
            $"These generated study pages are stale: {string.Join(", ", stale)}. Refresh them with `{StudyPages.RefreshCommand}`.");
    }

    [Fact]
    public void Render_WritesAPathABlindListAndAKeyForEveryFamilyDefinition()
    {
        var definitions = FamilySet.All();

        Assert.Equal(definitions.Count * 3 + 4, StudyPageSet.Pages.Count);
        Assert.All(definitions, definition =>
        {
            Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.PathPagePath(definition.Family));
            Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.BlindPagePath(definition.Family));
            Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.BlindKeyPath(definition.Family));
        });
    }

    [Fact]
    public void Render_WritesTheStudyReadme()
    {
        Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.ReadmePath);

        var content = StudyPageSet.At(StudyPages.ReadmePath).Content;

        Assert.Contains("## Modes", content, StringComparison.Ordinal);
        Assert.Contains("Concept study", content, StringComparison.Ordinal);
        Assert.Contains("Specialization study", content, StringComparison.Ordinal);
        Assert.Contains("Comparative study", content, StringComparison.Ordinal);
        Assert.Contains("Guided derivation", content, StringComparison.Ordinal);
        Assert.Contains("Blind problem solving", content, StringComparison.Ordinal);
        Assert.Contains("Standalone reconstruction", content, StringComparison.Ordinal);
        Assert.Contains("(../README.md)", content, StringComparison.Ordinal);
        Assert.Contains("(../Problems/README.md)", content, StringComparison.Ordinal);
    }

    [Fact]
    public void TheStudyReadme_LinksEveryFamilysPathBlindListAndKey()
    {
        var content = StudyPageSet.At(StudyPages.ReadmePath).Content;

        foreach (var definition in FamilySet.All())
        {
            Assert.Contains($"({Path.GetFileName(StudyPages.PathPagePath(definition.Family))})", content, StringComparison.Ordinal);
            Assert.Contains($"({Path.GetFileName(StudyPages.BlindPagePath(definition.Family))})", content, StringComparison.Ordinal);
            Assert.Contains($"({Path.GetFileName(StudyPages.BlindKeyPath(definition.Family))})", content, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Render_WritesTheAllListsAndTheProgressSummary()
    {
        Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.AllBlindPagePath);
        Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.AllBlindKeyPath);
        Assert.Contains(StudyPageSet.Pages, page => page.RelativePath == StudyPages.ProgressPath);
    }

    [Fact]
    public void PathPagePath_NamesThePageUnderGeneratedStudy() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "path-boundary-maintenance.md"),
            StudyPages.PathPagePath(ConceptFamily.BoundaryMaintenance));

    [Fact]
    public void StudyDirectory_NamesTheGeneratedStudyFolder() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study"),
            StudyPages.StudyDirectory);

    [Fact]
    public void ProgressPath_NamesTheProgressPageUnderStudy() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "progress.md"),
            StudyPages.ProgressPath);

    [Fact]
    public void BlindPagePath_NamesThePageUnderGeneratedStudy() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "blind-boundary-maintenance.md"),
            StudyPages.BlindPagePath(ConceptFamily.BoundaryMaintenance));

    [Fact]
    public void AllBlindPagePath_NamesTheAllFamiliesPage() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "blind-all.md"),
            StudyPages.AllBlindPagePath);

    [Fact]
    public void AllBlindKeyPath_NamesTheAllFamiliesKey() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "blind-all-key.md"),
            StudyPages.AllBlindKeyPath);

    [Fact]
    public void BlindKeyPath_NamesTheKeyBesideTheList() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Study", "blind-recursive-decomposition-key.md"),
            StudyPages.BlindKeyPath(ConceptFamily.RecursiveDecomposition));

    [Fact]
    public void Write_PlacesEachPageUnderItsRelativePath()
    {
        var root = Directory.CreateTempSubdirectory("dsa-study-").FullName;

        try
        {
            StudyPages.Write(root, [new GeneratedPage(Path.Combine("Generated", "Study", "example.md"), "body")]);

            Assert.Equal("body", File.ReadAllText(Path.Combine(root, "Generated", "Study", "example.md")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
