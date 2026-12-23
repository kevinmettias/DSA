using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class MathematicalEconomicsTests
{
    [Fact]
    public void EnvelopeTheorem_MatchesOptimizerPartialDerivative()
    {
        Assert.Equal(EnvelopeTheorem.PartialDerivativeAtOptimizer(2.0), EnvelopeTheorem.ValueDerivative(2.0), 6);
        Assert.Equal(1.5, EnvelopeTheorem.PartialDerivativeAtOptimizer(3.0), 12);
    }

    [Fact]
    public void ZeroSumGames_HaveExpectedMinimaxValues()
    {
        Assert.Equal(0.0, ZeroSumGame.MinimaxValue(new double[,] { { 1, -1 }, { -1, 1 } }), 12);
        Assert.Equal(1.0, ZeroSumGame.MinimaxValue(new double[,] { { 3, 1 }, { 2, 0 } }), 12);
        Assert.Equal(0.5, ZeroSumGame.MinimaxValue(new double[,] { { 2, -1 }, { -1, 2 } }), 12);
        Assert.Equal(3, EnvelopeCorollaries.ShephardHicksianDemand(5, 3), 12);
        Assert.Equal(2, EnvelopeCorollaries.HotellingSupply(4), 12);
        Assert.Equal(5, EnvelopeCorollaries.RoyDemand(2, 10), 12);
        Assert.Equal(6, EnvelopeCorollaries.MyersonExpectedRevenue(0.5, 12), 12);
    }
}
