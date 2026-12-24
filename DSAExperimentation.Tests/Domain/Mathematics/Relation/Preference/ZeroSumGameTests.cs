using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class ZeroSumGameTests
{
    [Fact]
    public void ZeroSumGames_HaveExpectedMinimaxValues()
    {
        Assert.Equal(0.0, ZeroSumGame.MinimaxValue(new double[,] { { 1, -1 }, { -1, 1 } }), 12);
        Assert.Equal(1.0, ZeroSumGame.MinimaxValue(new double[,] { { 3, 1 }, { 2, 0 } }), 12);
        Assert.Equal(0.5, ZeroSumGame.MinimaxValue(new double[,] { { 2, -1 }, { -1, 2 } }), 12);
    }

    // Two-finger Morra has the value 0, and calling 2 or 3 in the proportion 7 : 5 wins 1/12 a round at odds and evens.
    [Fact]
    public void ZeroSumGames_OfOtherSizesHaveTheirPublishedValues()
    {
        Assert.Equal(1.0 / 12.0, ZeroSumGame.MinimaxValue(new double[,] { { -2, 3 }, { 3, -4 } }), 12);
        Assert.Equal(
            0.0, ZeroSumGame.MinimaxValue(new double[,] { { 0, 2, -3, 0 }, { -2, 0, 0, 3 }, { 3, 0, 0, -4 }, { 0, -3, 4, 0 } }), 12);
        Assert.Equal(2.0, ZeroSumGame.MinimaxValue(new double[,] { { 5, 2, 7 } }), 12);
    }
}
