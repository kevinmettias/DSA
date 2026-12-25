using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

public sealed class MultiAttributeDecisionTests
{
    [Fact]
    public void MultiAttributeDecision_ComputesWeightedScoresAndParetoFront()
    {
        Assert.Equal(2.0, MultiAttributeDecision.WeightedSum([1, 3], [1, 1]), 12);
        Assert.True(MultiAttributeDecision.Dominates([2, 3], [1, 2]));
        Assert.False(MultiAttributeDecision.Dominates([2, 2], [2, 2]));

        var front = MultiAttributeDecision.ParetoFront(
        [
            [3, 1],
            [2, 2],
            [1, 3],
            [1, 1],
        ]);
        Assert.Equal([0, 1, 2], front);
    }
}
