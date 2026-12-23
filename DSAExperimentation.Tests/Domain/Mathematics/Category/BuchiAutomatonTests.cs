using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class BuchiAutomatonTests
{
    [Fact]
    public void BuchiAutomaton_AcceptsUltimatelyPeriodicWords()
    {
        var buchi = new BuchiAutomaton(2, 0, new HashSet<int> { 1 }, (state, symbol) => symbol == 'a' ? 1 : 0);
        Assert.True(buchi.AcceptsUltimatelyPeriodic("", "a"));
        Assert.False(buchi.AcceptsUltimatelyPeriodic("", "b"));
    }
}
