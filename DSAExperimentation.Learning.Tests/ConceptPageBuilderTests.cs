using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The data a concept page is built from (ARCHITECTURE 21.4, P1.5-W1): the authored sections, the
// specialization records declared on or at the concept, the implementations those records name, and
// the problems the curated reductions group by variation. The index and measurements are passed in,
// so the rules are read without walking the corpus a second time.
public sealed partial class ConceptPageBuilderTests
{
    private static readonly Lazy<ConceptPage> Page = new(BuildMonotonePage);

    [Fact]
    public void Build_ReadsTheConceptsTitle() => Assert.Equal("Monotone boundary search", Page.Value.Title);

    [Fact]
    public void Build_CarriesOneAuthoredSectionPerTitle() => Assert.Equal(12, Page.Value.AuthoredSections.Count);

    [Fact]
    public void Build_CarriesTheRecordsDeclaredOnOrAtTheConcept() =>
        Assert.Equal(
            [
                "Specialization: Monotone boundary search to Answer search over an integer range",
                "Specialization: Monotone boundary search to Lower bound over a sorted array",
            ],
            Page.Value.Specializations.Select(specialization => specialization.Heading));

    [Fact]
    public void Build_NamesTheImplementationsTheRecordsName()
    {
        var identities = Page.Value.Implementations.Select(implementation => implementation.Identity).ToList();

        Assert.Contains("DSAExperimentation.Algorithms.Sequences.Searching.BinarySearch", identities);
        Assert.Contains("DSAExperimentation.Algorithms.Sequences.Searching.MonotonePredicateSearch", identities);
    }

    [Fact]
    public void Build_CarriesTheProblemsGroupedByVariation() => Assert.Equal(6, Page.Value.Applications.Count);

    [Fact]
    public void Build_AddsTheLibraryTypesTheCurationNames()
    {
        var page = ConceptPageBuilder.Build(
            typeof(FrontierExploration),
            Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts"),
            [],
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));

        var entry = Assert.Single(
            page.Implementations,
            implementation => implementation.Identity
                == "DSAExperimentation.Relations.Graphs.Traversal.BreadthFirst.BreadthFirstTraversal");

        Assert.NotNull(entry.CuratedSource);
        Assert.Equal(0, entry.ReachingStrategies);
    }

    [Fact]
    public void Build_StatesTheImplementationAlternativesOfTheRangeAggregationConfigurations()
    {
        var page = ConceptPageBuilder.Build(
            typeof(RangeAggregation),
            Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts"),
            [],
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));
        var fenwick = page.Implementations.Single(
            implementation => implementation.Identity.StartsWith(
                "DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick.FenwickTree", StringComparison.Ordinal));
        var segment = page.Implementations.Single(
            implementation => implementation.Identity == "DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment.SegmentTree`2");

        Assert.Contains(fenwick.Alternatives ?? [], alternative => alternative.Identity == segment.Identity);
        Assert.Contains(segment.Alternatives ?? [], alternative => alternative.Identity == fenwick.Identity);
    }

    [Fact]
    public void Build_CarriesTheCuratedProposalsForTheConcept()
    {
        var page = ConceptPageBuilder.Build(
            typeof(PartitionMaintenance),
            Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts"),
            [],
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));

        var proposed = Assert.Single(page.Proposed);

        Assert.Equal("Number of Islands", proposed.Title);
        Assert.Null(proposed.Variation);
    }

    [Fact]
    public void Build_AddsTheDomainModelsTheCurationNames()
    {
        var page = ConceptPageBuilder.Build(
            typeof(ConstraintRule),
            Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts"),
            [],
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));

        var entry = Assert.Single(
            page.Implementations,
            implementation => implementation.Identity.Contains("PairwiseAllDifferent", StringComparison.Ordinal));

        Assert.NotNull(entry.CuratedSource);
    }

    private static ConceptPage BuildMonotonePage() =>
        ConceptPageBuilder.Build(
            typeof(MonotoneBoundarySearch),
            Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts"),
            [],
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));
}
