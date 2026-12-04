using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// The twelve authored sections of ARCHITECTURE 21.4 and their one order (P1.5-W1): declared once in
// ConceptSections, and read from a concept's Markdown so a section the document omits comes back with
// no body. The page fixture carries two of the twelve and omits the rest.
public sealed partial class ConceptSectionsTests
{
    [Fact]
    public void Titles_AreTheTwelveInArchitecturesOrder() =>
        Assert.Equal(
            [
                "Definition",
                "Mathematical foundations",
                "Computational model",
                "Preconditions",
                "Invariants",
                "Derivation",
                "General implementation",
                "Specialization axes",
                "Failure conditions",
                "Deviations",
                "Complexity",
                "Interview derivation",
            ],
            ConceptSections.Titles);

    [Fact]
    public void Marker_IsTheLevelTwoHeadingTheSectionsAreWrittenUnder() => Assert.Equal("##", ConceptSections.Marker);

    [Fact]
    public void BodiesOf_ReturnsOneSectionPerTitleInOrder() =>
        Assert.Equal(ConceptSections.Titles, ConceptSections.BodiesOf(FixtureDocument()).Select(section => section.Title));

    [Fact]
    public void BodiesOf_ReadsTheSectionsTheDocumentCarries()
    {
        var sections = ConceptSections.BodiesOf(FixtureDocument());

        Assert.Contains("fixture's definition", DefinitionOf(sections), StringComparison.Ordinal);
        Assert.NotNull(sections.Single(section => section.Title == "Complexity").Body);
    }

    [Fact]
    public void BodiesOf_LeavesASectionTheDocumentOmitsWithNoBody()
    {
        var sections = ConceptSections.BodiesOf(FixtureDocument());
        var omitted = sections.Where(section => section.Body is null).Select(section => section.Title).ToList();

        Assert.Contains("Preconditions", omitted);
        Assert.Contains("Definition", sections.Where(section => section.Body is not null).Select(section => section.Title));
    }

    [Fact]
    public void BodyUnder_ReadsTheProseUntilTheNextLevelTwoHeading() =>
        Assert.Equal(
            "body line\n\n### A subsection\n\nmore",
            ConceptSections.BodyUnder("## Section\n\nbody line\n\n### A subsection\n\nmore\n\n## Next\n\nother", "Section"));

    [Fact]
    public void BodyUnder_AHeadingTheDocumentLacks_ReturnsNull() =>
        Assert.Null(ConceptSections.BodyUnder("# Only\n\nprose", "Section"));

    [Fact]
    public void BodyUnder_AHeadingWithNoProse_ReturnsNull() =>
        Assert.Null(ConceptSections.BodyUnder("## Section\n\n## Next\n\nprose", "Section"));

    private static string DefinitionOf(IReadOnlyList<ConceptSection> sections) =>
        sections.Single(section => section.Title == "Definition").Body ?? string.Empty;

    private static string FixtureDocument() =>
        File.ReadAllText(ConceptDocuments.PathOf(typeof(PageFixtureConcept), FixtureConceptsFolder()));

    private static string FixtureConceptsFolder() =>
        Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning.Tests"), "Concepts");
}
