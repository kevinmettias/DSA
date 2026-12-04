using DSAExperimentation.LeetCode.Solutions.ChalkboardXorGame;

namespace DSAExperimentation.LeetCode.Solutions.Tests.ChalkboardXorGame;

public sealed partial class ChalkboardXorGameDomainTests
{
    // The domain reads the strategy's one bound: true at it, false past it.
    [Fact]
    public void IsInDomain_TrueAtTheBoundAndFalsePastIt()
    {
        var largest = ChalkboardXorGameSolution.LargestMaskableElementCount;

        Assert.True(ChalkboardXorGameDomain.IsInDomain(new int[largest]));
        Assert.False(ChalkboardXorGameDomain.IsInDomain(new int[largest + 1]));
    }

    // The refusal reads the same declaration, so it accepts the bound and refuses past it.
    [Fact]
    public void Refusal_RefusesPastTheBound()
    {
        var largest = ChalkboardXorGameSolution.LargestMaskableElementCount;

        Assert.Equal(1UL << largest, ChalkboardXorGameSolution.SubsetMaskBound(largest));
        Assert.Throws<ArgumentOutOfRangeException>(() => ChalkboardXorGameSolution.SubsetMaskBound(largest + 1));
    }
}
