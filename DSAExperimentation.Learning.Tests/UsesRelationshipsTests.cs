using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Algorithms.Sequences.Searching;

namespace DSAExperimentation.Learning.Tests;

// A strategy's library reach (P1.2): the composed Koko strategy uses the library's monotone search,
// and the hand-rolled one reaches nothing from the library and says so rather than vanishing.
public sealed partial class UsesRelationshipsTests
{
    [Fact]
    public void OfSolution_TheComposedKokoStrategy_UsesTheMonotoneSearch() =>
        Assert.Contains(
            UsesRelationships.OfSolution(Koko()),
            row => row.From.EndsWith(".MinEatingSpeedByPredicateSearch", StringComparison.Ordinal)
                && row.To == typeof(MonotonePredicateSearch).FullName
                && row.Kind == RelationshipKind.Uses
                && row.Evidence == EvidenceClass.Derived);

    [Fact]
    public void OfSolution_TheManualKokoStrategy_ReachesNoLibraryType() =>
        Assert.Contains(
            UsesRelationships.OfSolution(Koko()),
            row => row.From.EndsWith(".MinEatingSpeedByManualBisection", StringComparison.Ordinal)
                && row.To == UsesRelationships.NoLibraryType);

    private static Type Koko() =>
        EnrolledStrategies.Solutions().Single(solution => solution.Name == "KokoEatingBananasSolution");
}
