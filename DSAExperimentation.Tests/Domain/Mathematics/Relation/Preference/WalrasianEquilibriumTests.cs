using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

// The Walrasian fixed point is price 4 and the resulting allocation clears both markets.
public sealed class WalrasianEquilibriumTests
{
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
}
