using DSAExperimentation.Relations.Graphs.Frames;

namespace DSAExperimentation.Tests.Relations.Graphs.Frames;

public sealed class CounterfactualLogicTests
{
    [Fact]
    public void CounterfactualLogic_HoldsUnderClosestAntecedent()
    {

        Assert.True(CounterfactualLogic.Holds([true, true], [false, true], [1, 1], 0));
        Assert.False(CounterfactualLogic.Holds([true, true], [false, false], [1, 1], 0));
    }
}
