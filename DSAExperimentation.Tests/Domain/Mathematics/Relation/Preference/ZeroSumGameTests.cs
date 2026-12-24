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
}
