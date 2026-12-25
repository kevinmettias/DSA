using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class IdentificationInTheLimitTests
{
    [Fact]
    public void IdentificationInTheLimit_DistinguishesExBcAndFin()
    {
        Assert.True(IdentificationInTheLimit.Satisfies(
            [0, 1, 1, 1], new HashSet<int> { 1 }, InferenceCriterion.Ex, stabilizationStart: 1));
        Assert.False(IdentificationInTheLimit.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Ex, stabilizationStart: 1));
        Assert.True(IdentificationInTheLimit.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Bc, stabilizationStart: 1));
        Assert.True(IdentificationInTheLimit.Satisfies(
            [0, 1, 2, 1], new HashSet<int> { 1, 2 }, InferenceCriterion.Fin, maximumMindChanges: 3));
        Assert.Equal(3, IdentificationInTheLimit.MindChanges([0, 1, 2, 1]));
    }
}
