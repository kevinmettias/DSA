using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class SupportingPricesTests
{
    // The first agent likes the first good twice as much as the second one, and the other agent the other way round. Each good
    // belongs to whoever likes it more; the other way the two would swap.
    [Fact]
    public void Of_GoodsWithThoseWhoLikeThemMost_HasPricesBetweenTheirTastes()
    {
        double[][] utilities = [[2, 1], [1, 2]];
        var prices = SupportingPrices.Of(utilities, [[1, 0], [0, 1]]);

        Assert.NotNull(prices);
        Assert.InRange(prices[0] / prices[1], 0.5, 2);
        Assert.Null(SupportingPrices.Of(utilities, [[0, 1], [1, 0]]));

        // Both hold some of both, though they value them differently.
        Assert.Null(SupportingPrices.Of(utilities, [[0.5, 0.5], [0.5, 0.5]]));

        // The first agent holds everything, so only its own taste counts.
        var alone = SupportingPrices.Of(utilities, [[1, 1], [0, 0]]);
        Assert.NotNull(alone);
        Assert.Equal(2, alone[0] / alone[1], 9);
    }

    // The theorem in both directions. With linear utilities two agents can gain exactly when one of them holds something that is
    // worth relatively more to the other, which does not need prices to decide.
    [Fact]
    public void Of_RandomAllocationsBetweenTwo_ExistExactlyForTheEfficientOnes()
    {
        var random = new Random(63);
        var (efficient, wasteful) = (0, 0);

        for (var trial = 0; trial < 1500; trial++)
        {
            double[][] utilities = [.. Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 3).Select(_ => (double)random.Next(1, 5)).ToArray())];
            double[][] allocation = [.. Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 3).Select(_ => (double)Math.Max(0, random.Next(-2, 3))).ToArray())];
            var canGain = Enumerable.Range(0, 9).Any(pair => allocation[0][pair / 3] > 0 && allocation[1][pair % 3] > 0
                && utilities[0][pair % 3] * utilities[1][pair / 3] > utilities[0][pair / 3] * utilities[1][pair % 3]);
            var prices = SupportingPrices.Of(utilities, allocation);

            Assert.Equal(canGain, prices is null);
            (efficient, wasteful) = canGain ? (efficient, wasteful + 1) : (efficient + 1, wasteful);
            AssertNobodyWantsToTrade(prices, utilities, allocation);
        }

        Assert.True(efficient > 200 && wasteful > 200);
    }

    // Any weights make an efficient allocation of many goods among many agents: give each good to whom it is worth most.
    [Fact]
    public void Of_AnAllocationThatMaximizesWeightedUtility_ExistsAmongMany()
    {
        var random = new Random(64);

        for (var trial = 0; trial < 60; trial++)
        {
            double[][] utilities = [.. Enumerable.Range(0, 5).Select(_ => Enumerable.Range(0, 7).Select(_ => random.NextDouble()).ToArray())];
            double[] weights = [.. Enumerable.Range(0, 5).Select(_ => random.NextDouble() + 0.1)];
            var allocation = Enumerable.Range(0, 5).Select(_ => new double[7]).ToArray();

            for (var good = 0; good < 7; good++)
            {
                allocation[Enumerable.Range(0, 5).MaxBy(agent => weights[agent] * utilities[agent][good])][good] = 1 + random.NextDouble();
            }

            var prices = SupportingPrices.Of(utilities, allocation);
            Assert.NotNull(prices);
            AssertNobodyWantsToTrade(prices, utilities, allocation);
        }
    }

    [Fact]
    public void Of_MissingOrNegativeAmounts_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => SupportingPrices.Of([[1, 1]], [[1, -1]]));
        Assert.Throws<ArgumentException>(() => SupportingPrices.Of([[1, 1], [1, 1]], [[1, 1]]));
    }

    // For its money an agent gets the most from the good with the highest utility per unit of price.
    private static void AssertNobodyWantsToTrade(double[]? prices, double[][] utilities, double[][] allocation)
    {
        foreach (var (worth, amounts) in prices is null ? [] : utilities.Zip(allocation))
        {
            Assert.All(prices!, price => Assert.True(price > 0));
            var wealth = amounts.Zip(prices!, (amount, price) => amount * price).Sum();
            Assert.Equal(wealth * worth.Zip(prices!, (unit, price) => unit / price).Max(), amounts.Zip(worth, (amount, unit) => amount * unit).Sum(), 8);
        }
    }
}
