using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

// Consumer demand max 2x+y subject to x+2y<=6, x<=4, y<=2 has known optimum (4,1) with utility 9;
// producer profit at price 2 is the conjugate max 2q-q^2 = 1; the Walrasian fixed point is price 4
// and the resulting allocation clears both markets; preferences are reflexive and transitive.
public sealed class MicroeconomicsTests
{
    [Fact]
    public void ConsumerDemand_MatchesKnownOptimum()
    {
        var demand = Microeconomics.Demand(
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
        Assert.Equal(1.0, Microeconomics.Profit(2.0, [0, 0.5, 1, 1.5, 2]), 12);
    }

    [Fact]
    public void WalrasianEquilibrium_ClearsMarkets()
    {
        var allocation = WalrasianEquilibrium.Compute();

        Assert.Equal(4, allocation.PriceLevel);
        Assert.Equal(1.0, allocation.FirstAgentX + allocation.SecondAgentX, 12);
        Assert.Equal(4.0, allocation.FirstAgentY + allocation.SecondAgentY, 12);
        Assert.Equal(0.5, allocation.FirstAgentX, 12);
        Assert.Equal(2.0, allocation.FirstAgentY, 12);
    }

    [Fact]
    public void UtilityPreference_IsReflexiveAndTransitive()
    {
        IPreference<double> preference = new UtilityPreference<double>(new LinearUtility());
        double[] items = [1, 2, 3];

        foreach (var left in items)
        {
            Assert.True(preference.AtLeastAsGoodAs(left, left));

            foreach (var middle in items)
            {
                foreach (var right in items)
                {
                    if (preference.AtLeastAsGoodAs(left, middle) && preference.AtLeastAsGoodAs(middle, right))
                    {
                        Assert.True(preference.AtLeastAsGoodAs(left, right));
                    }
                }
            }
        }
    }

    private sealed class LinearUtility : IUtility<double>
    {
        public double Utility(double item) => item;
    }
}
