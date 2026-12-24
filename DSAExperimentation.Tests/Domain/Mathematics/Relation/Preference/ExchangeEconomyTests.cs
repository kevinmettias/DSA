using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class ExchangeEconomyTests
{
    // Each agent owns two units of one good and likes the product of both, so at equal prices they swap one unit.
    [Fact]
    public void TwoAgents_SwapUntilBothAreContent()
    {
        var economy = new ExchangeEconomy([[2, 0], [0, 2]], (_, bundle) => bundle[0] * bundle[1]);

        Assert.True(economy.IsEquilibrium([1, 1], [[1, 1], [1, 1]]));
        Assert.True(economy.IsEfficient([[1, 1], [1, 1]]));
        Assert.False(economy.IsEquilibrium([1, 1], [[2, 0], [0, 2]]));
        Assert.False(economy.IsEfficient([[2, 0], [0, 2]]));
        Assert.False(economy.IsEquilibrium([2, 1], [[1, 1], [1, 1]]));
        Assert.Equal(9, economy.Allocations().Count());
    }

    // The first welfare theorem, decided for every price up to 3 in economies without ties.
    [Fact]
    public void WithoutTies_EveryEquilibriumIsEfficient()
    {
        var random = new Random(280);
        var (equilibria, inefficient) = (0, 0);
        for (var round = 0; round < 150; round++)
        {
            int[][] endowments = [[random.Next(3), random.Next(3)], [random.Next(3), random.Next(3)]];
            var economy = new ExchangeEconomy(endowments, WithoutTies(random));
            foreach (var allocation in economy.Allocations())
            {
                var efficient = economy.IsEfficient(allocation);
                inefficient += efficient ? 0 : 1;
                for (var price = 0; price < 16; price++)
                {
                    if (economy.IsEquilibrium([price / 4, price % 4], allocation))
                    {
                        equilibria++;
                        Assert.True(efficient, $"round {round}, prices {price / 4} and {price % 4}");
                    }
                }
            }
        }

        Assert.True(equilibria > 100, $"{equilibria} equilibria");
        Assert.True(inefficient > 100, $"{inefficient} inefficient allocations");
    }

    // The theorem needs an agent that always wants more. Here the owner does not care and the other cannot pay.
    [Fact]
    public void AnAgentThatDoesNotCare_CanBlockAnImprovement()
    {
        var economy = new ExchangeEconomy([[1], [0]], (agent, bundle) => agent == 0 ? 0.0 : bundle[0]);

        Assert.True(economy.IsEquilibrium([1], [[1], [0]]));
        Assert.False(economy.IsEfficient([[1], [0]]));
        Assert.True(economy.IsEfficient([[0], [1]]));
    }

    // The second agent wants nothing, so only the price keeps the first from holding both units.
    // When the good is free, the first asks for a third unit that does not exist.
    [Fact]
    public void ABundleThatCannotBePaid_IsNoEquilibrium()
    {
        var economy = new ExchangeEconomy([[1], [1]], (agent, bundle) => agent == 0 ? bundle[0] : 0.0);

        Assert.True(economy.IsEquilibrium([1], [[1], [1]]));
        Assert.False(economy.IsEquilibrium([1], [[2], [0]]));
        Assert.False(economy.IsEquilibrium([0], [[2], [0]]));
    }

    // Both agents would be content here, but together they hold three units of the first good and there are two.
    [Theory]
    [InlineData(2, 1)]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    public void AnAllocationOfOtherGoods_IsRefused(int first, int second)
    {
        var economy = new ExchangeEconomy([[1, 0], [1, 0]], (_, bundle) => bundle[0]);
        int[][] allocation = [[first, 0], [second, 0]];

        Assert.Throws<ArgumentException>(() => economy.IsEquilibrium([0, 1], allocation));
        Assert.Throws<ArgumentException>(() => economy.IsEfficient(allocation));
        Assert.Throws<ArgumentException>(() => economy.IsEfficient([[2, 0]]));
    }

    [Fact]
    public void ANegativePrice_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new ExchangeEconomy([[1], [0]], (_, bundle) => bundle[0]).IsEquilibrium([-1], [[1], [0]]));

    // A utility for each bundle an agent is asked about, no two of them equal; more of a good is not always better.
    private static Func<int, IReadOnlyList<int>, double> WithoutTies(Random random)
    {
        var known = new Dictionary<(int, int, int), double>();
        return (agent, bundle) =>
        {
            var key = (agent, bundle[0], bundle[1]);
            if (!known.TryGetValue(key, out var value))
            {
                value = (3.0 * random.NextDouble()) + bundle[0] + bundle[1];
                known[key] = value;
            }

            return value;
        };
    }
}
