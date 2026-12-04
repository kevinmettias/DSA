using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Tests;

// The strategies the catalog harness enrolls (P1.2): found by its own discovery, never a hand-kept
// list, so the index's strategy ends and these tests read the same rule.
public sealed partial class EnrolledStrategiesTests
{
    [Fact]
    public void Solutions_IncludeTheKokoQuestion() =>
        Assert.Contains(EnrolledStrategies.Solutions(), solution => solution.Name == "KokoEatingBananasSolution");

    [Fact]
    public void NamesOf_TheKokoQuestion_AreItsTwoStrategyMethods() =>
        Assert.Equal(
            ["MinEatingSpeedByManualBisection", "MinEatingSpeedByPredicateSearch"],
            EnrolledStrategies.NamesOf(Koko()).Order(StringComparer.Ordinal));

    private static Type Koko() =>
        EnrolledStrategies.Solutions().Single(solution => solution.Name == "KokoEatingBananasSolution");
}
