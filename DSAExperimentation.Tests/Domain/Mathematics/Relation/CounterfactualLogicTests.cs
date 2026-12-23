using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class CounterfactualLogicTests
{
    [Fact]
    public void CounterfactualLogic_HoldsUnderClosestAntecedent()
    {

        Assert.True(CounterfactualLogic.Holds([true, true], [false, true], [1, 1], 0));
        Assert.False(CounterfactualLogic.Holds([true, true], [false, false], [1, 1], 0));
    }
}
