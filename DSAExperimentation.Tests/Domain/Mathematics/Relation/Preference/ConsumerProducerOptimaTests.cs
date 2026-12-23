using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

// Consumer demand max 2x+y subject to x+2y<=6, x<=4, y<=2 has known optimum (4,1) with utility 9;
// producer profit at price 2 is the conjugate max 2q-q^2 = 1.
public sealed class ConsumerProducerOptimaTests
{
    [Fact]
    public void ConsumerDemand_MatchesKnownOptimum()
    {
        var demand = ConsumerProducerOptima.Demand(
            [2, 1],
            [[1, 2], [1, 0], [0, 1]],
            [6, 4, 2]);

        Assert.Equal(9.0, demand.Objective, 9);
        Assert.Equal(4.0, demand.Primal[0], 9);
        Assert.Equal(1.0, demand.Primal[1], 9);
    }

    [Fact]
    public void ProducerProfit_IsConvexConjugate()
    {
        Assert.Equal(1.0, ConsumerProducerOptima.Profit(2.0, [0, 0.5, 1, 1.5, 2]), 12);
    }
}
