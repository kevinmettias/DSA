using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// Which concepts to know before another. The expected lists are read off the generated relationship
// page by hand.
public sealed class ConceptPrerequisitesTests
{
    private const string Source = "a test";

    private static readonly ConceptPrerequisites Curated = ConceptPrerequisites.Curated();

    [Fact]
    public void AConcept_NeedsTheLawItRequiresAndThePartItComposes() =>
        Assert.Equal([typeof(AlgebraicLaw), typeof(TreeFold)], Curated.Of(typeof(RangeAggregation)));

    [Fact]
    public void AConcept_NeedsWhatItRefinesOrRepresents()
    {
        Assert.Equal([typeof(GraphFold)], Curated.Of(typeof(DagFold)));
        Assert.Equal([typeof(DagFold)], Curated.Of(typeof(MemoizedRecurrence)));
        Assert.Empty(Curated.Of(typeof(GraphFold)));
    }

    [Fact]
    public void Prerequisites_AreFollowedBackToTheStart()
    {
        Assert.Equal(
            Names(typeof(MemoizedRecurrence), typeof(DagFold), typeof(GraphFold)),
            Names([.. Curated.AllOf(typeof(AdversarialSearch))]));
        Assert.Equal(
            Names(
                typeof(DagFold),
                typeof(TreeFold),
                typeof(BinaryTreeFold),
                typeof(RangeAggregation),
                typeof(MaintainedFold),
                typeof(PrefixDifference),
                typeof(MemoizedRecurrence),
                typeof(AdversarialSearch),
                typeof(ImpartialGameValue),
                typeof(RetrogradeAnalysis)),
            Names([.. Curated.NeededBy(typeof(GraphFold))]));
    }

    // An ordered set reduces to a lower bound, and a memoized recurrence is an alternative to bounded
    // optimization. Neither has to be met first.
    [Fact]
    public void AReductionOrAnAlternative_OrdersNothing()
    {
        Assert.Empty(Curated.Of(typeof(OrderedSet)));
        Assert.DoesNotContain(typeof(OrderedSet), Curated.NeededBy(typeof(LowerBoundSearch)));
        Assert.Empty(Curated.Of(typeof(BoundedOptimization)));
    }

    // Two statements of one order, written down apart: no family studies a concept before one it needs.
    [Fact]
    public void NoFamily_StudiesAConceptBeforeOneItNeeds()
    {
        var offences = FamilySet.All().SelectMany(family => family.StudyOrder.SelectMany((concept, at) =>
            family.StudyOrder.Skip(at + 1)
                .Where(Curated.AllOf(concept).Contains)
                .Select(needed => $"{family.Title}: {concept.Name} comes before {needed.Name}")));

        Assert.Empty(offences);
    }

    [Fact]
    public void ACircle_IsRefused()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ConceptPrerequisites.Of(
            [typeof(GraphFold), typeof(DagFold), typeof(TreeFold)],
            [
                Relationship.Refines(typeof(DagFold), typeof(GraphFold), Source),
                Relationship.Refines(typeof(TreeFold), typeof(DagFold), Source),
                Relationship.Requires(typeof(DagFold), typeof(TreeFold), Source),
            ]));

        Assert.Contains("prerequisite of itself", error.Message, StringComparison.Ordinal);
    }

    private static string[] Names(params Type[] concepts) =>
        [.. concepts.Select(concept => concept.Name).Order(StringComparer.Ordinal)];
}
