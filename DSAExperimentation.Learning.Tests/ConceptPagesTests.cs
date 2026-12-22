using DSAExperimentation.LeetCode.Catalog;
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

        Assert.Equal(concepts + 6, Pages.Value.Count);
        Assert.Contains(Pages.Value, page => page.RelativePath == ConceptPages.ReadmePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == RelationshipMap.RelativePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == SpecializationIndex.RelativePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == SpecializationMatrixPage.RelativePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == EvidencePage.RelativePath);
        Assert.Contains(Pages.Value, page => page.RelativePath == CoveragePage.RelativePath);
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

    [Fact]
    public void TheReadme_LinksTheRepositoryDocumentationMap() =>
        Assert.Contains(
            "[DOCUMENTS.md](../../DOCUMENTS.md)",
            Pages.Value.Single(page => page.RelativePath == ConceptPages.ReadmePath).Content,
            StringComparison.Ordinal);

    // The concept index is the guided front door, so each family lists its concepts in the order the
    // family's definition studies them rather than alphabetically, the same order its path teaches.
    [Fact]
    public void TheReadme_ListsEachFamilysConceptsInItsStudyOrder()
    {
        var lines = Pages.Value.Single(page => page.RelativePath == ConceptPages.ReadmePath).Content
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n');

        foreach (var definition in FamilySet.All())
        {
            var heading = $"## [{definition.Title}]({StudyPages.LinkFromGeneratedRoot(definition.Family)})";
            var start = Array.IndexOf(lines, heading);

            Assert.True(start >= 0, $"The index has no {definition.Title} section.");
            var actual = lines[(start + 1)..]
                .TakeWhile(line => line.Length == 0 || line.StartsWith("- ", StringComparison.Ordinal))
                .Where(line => line.StartsWith("- ", StringComparison.Ordinal))
                .ToList();
            var expected = definition.StudyOrder
                .Select(type => $"- [{ConceptSet.InstanceOf(type).Title}]({ConceptPages.ReadmeLinkOf(type)})")
                .ToList();

            Assert.Equal(expected, actual);
        }
    }

    private static string PageOf(Type conceptType) =>
        Pages.Value.Single(page => page.RelativePath == ConceptPages.RelativePathOf(conceptType)).Content;

    // A specialization record is stated on both of its concepts' pages, so a reader who meets either
    // end sees the record and can follow it to the other.
    [Fact]
    public void EverySpecializationRecord_IsStatedOnBothOfItsPages()
    {
        var records = ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(ConceptSet.SpecializationRecordsOf);

        foreach (var record in records)
        {
            var heading = ConceptDocuments.SpecializationHeading(
                ConceptSet.InstanceOf(record.From.Type),
                ConceptSet.InstanceOf(record.To.Type));

            Assert.Contains(heading, PageOf(record.From.Type), StringComparison.Ordinal);
            Assert.Contains(heading, PageOf(record.To.Type), StringComparison.Ordinal);
        }
    }

    // A proposed application is stated on its concept's page with the question's address and the
    // concept it would apply, in the shape the problem index also lists.
    [Fact]
    public void EveryProposedApplication_IsStatedOnItsConceptPage()
    {
        var proposed = CuratedRelationships.All.Where(relationship => relationship.Evidence == EvidenceClass.Proposed);

        foreach (var relationship in proposed)
        {
            var question = LeetCodeCatalog.Question(ConceptApplications.SlugOf(relationship.From.Type));
            var page = PageOf(relationship.To.Type);

            Assert.Contains(question.Url.AbsoluteUri, page, StringComparison.Ordinal);
            Assert.Contains($"would apply {ConceptSet.InstanceOf(relationship.To.Type).Title}", page, StringComparison.Ordinal);
        }
    }

    // Every curated concept-to-concept edge is stated on both of its pages: the relationship's
    // related section filters either end, so a renderer change that dropped one side would leave the
    // graph readable from one page only.
    [Fact]
    public void EveryConceptPair_IsLinkedOnBothOfItsPages()
    {
        var pairs = CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .ToList();

        foreach (var relationship in pairs)
        {
            var fromPage = Pages.Value.Single(page => page.RelativePath == ConceptPages.RelativePathOf(relationship.From.Type));
            var toPage = Pages.Value.Single(page => page.RelativePath == ConceptPages.RelativePathOf(relationship.To.Type));

            Assert.Contains(ConceptPages.ConceptLinkTo(relationship.To.Type), fromPage.Content, StringComparison.Ordinal);
            Assert.Contains(ConceptPages.ConceptLinkTo(relationship.From.Type), toPage.Content, StringComparison.Ordinal);
        }
    }

    // The review's safeguard against abstraction hiding mechanics: every concept page names at least
    // one type that realizes it, so the index never offers a concept the code does not show.
    [Fact]
    public void EveryConceptPage_NamesAtLeastOneImplementation()
    {
        var findings = ConceptSet.TypesIn(typeof(Concept).Assembly)
            .Select(conceptType => (conceptType, Page: Pages.Value.Single(
                page => page.RelativePath == ConceptPages.RelativePathOf(conceptType))))
            .Where(entry => entry.Page.Content.Contains("none recorded for this concept", StringComparison.Ordinal))
            .Select(entry => $"{entry.conceptType.Name}'s page names no implementation.")
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
