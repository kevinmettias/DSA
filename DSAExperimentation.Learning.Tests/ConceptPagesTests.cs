using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated concept pages (ARCHITECTURE 21.4, P1.5-W1): the committed files are regenerated and
// compared, so a page that no longer matches the code fails rather than being trusted, and the file
// names are fixed. Generation is separated from correctness: the renderer's own rules are proved over
// a fixture in ConceptPageRendererTests, and this class holds the freshness of the whole set.
public sealed partial class ConceptPagesTests
{
    // One computation of every page per test process: it walks the index and judges the slice
    // strategies, and each test reads the same result.
    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Pages = new(ConceptPages.Render);

    [Fact]
    public void GeneratedPages_MatchTheCode()
    {
        var stale = Pages.Value
            .Where(page => Normalized(Committed(page.RelativePath)) != Normalized(page.Content))
            .Select(page => page.RelativePath)
            .ToList();

        Assert.True(
            stale.Count == 0,
            $"These generated pages are stale: {string.Join(", ", stale)}. Refresh them with `{ConceptPages.RefreshCommand}`.");
    }

    [Fact]
    public void Render_WritesAPageForEveryConceptTheReadmeAndTheMap()
    {
        var concepts = ConceptSet.TypesIn(typeof(Concept).Assembly).Count;

        Assert.Equal(concepts + 2, Pages.Value.Count);
        Assert.Contains(Pages.Value, page => page.RelativePath == ConceptPages.ReadmePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == RelationshipMap.RelativePath);
    }

    [Fact]
    public void RelativePathOf_NamesThePageUnderGeneratedConcepts() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "Concepts", "MonotoneBoundarySearch.md"),
            ConceptPages.RelativePathOf(typeof(MonotoneBoundarySearch)));

    [Fact]
    public void Write_PlacesEachPageUnderItsRelativePath()
    {
        var root = Directory.CreateTempSubdirectory("dsa-pages-").FullName;

        try
        {
            ConceptPages.Write(root, [new GeneratedPage(Path.Combine("Generated", "example.md"), "body")]);

            Assert.Equal("body", File.ReadAllText(Path.Combine(root, "Generated", "example.md")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ReadmePath_NamesTheGeneratedReadme() =>
        Assert.Equal(
            Path.Combine("DSAExperimentation.Learning", "Generated", "README.md"),
            ConceptPages.ReadmePath);

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
