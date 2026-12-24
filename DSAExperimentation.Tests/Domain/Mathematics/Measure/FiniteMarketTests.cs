using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class FiniteMarketTests
{
    // The theorem on markets of up to four assets and five states: there is either a portfolio that wins without risk or a price
    // above 0 for each state, and never both. Both answers prove themselves.
    [Fact]
    public void ArbitrageAndStatePrices_RandomMarkets_ExactlyOneExists()
    {
        var random = new Random(1979);
        var (arbitrages, fair) = (0, 0);

        for (var round = 0; round < 3000; round++)
        {
            var assets = random.Next(1, 5);
            double[][] payoffs = [.. Enumerable.Range(0, random.Next(1, 6)).Select(_ => Enumerable.Range(0, assets).Select(_ => (double)random.Next(-3, 7)).ToArray())];

            // Half of the markets get their prices from prices of the states, some of them 0, which is not enough.
            var states = payoffs.Select(_ => random.Next(0, 5) / 4.0).ToArray();
            double[] prices = [.. Enumerable.Range(0, assets).Select(asset => round % 2 == 0 ? random.Next(-3, 7) : states.Zip(payoffs, (price, row) => price * row[asset]).Sum())];
            var market = new FiniteMarket(prices, payoffs);
            var (portfolio, statePrices) = (market.Arbitrage(), market.StatePrices());

            Assert.NotEqual(portfolio is null, statePrices is null);

            if (portfolio is not null)
            {
                arbitrages++;
                var cost = portfolio.Zip(prices, (held, price) => held * price).Sum();
                double[] gains = [.. payoffs.Select(row => row.Zip(portfolio, (pays, held) => pays * held).Sum())];
                Assert.True(cost <= 1e-9 && gains.Min() >= -1e-9 && gains.Sum() - cost > 1e-3);
            }
            else
            {
                fair++;
                Assert.All(statePrices!, price => Assert.True(price > 0));
                Assert.All(Enumerable.Range(0, assets), asset => Assert.Equal(prices[asset], statePrices!.Zip(payoffs, (price, row) => price * row[asset]).Sum(), 1e-9));
            }
        }

        Assert.True(arbitrages > 500 && fair > 500, $"{arbitrages} and {fair}");
    }

    // One stock and a loan, where the prices of the states are the known probability, discounted.
    [Fact]
    public void StatePrices_OfAStockAndALoan_AreTheDiscountedRiskNeutralProbabilities()
    {
        var random = new Random(1980);

        for (var round = 0; round < 500; round++)
        {
            var (spot, up, down, rate) = (1 + (random.NextDouble() * 200), 0.8 + random.NextDouble(), 0.4 + random.NextDouble(), random.NextDouble() * 0.3);
            var market = new FiniteMarket([spot, 1], [[spot * up, 1 + rate], [spot * down, 1 + rate]]);
            var prices = market.StatePrices();

            Assert.Equal(AssetPricing.IsArbitrageFree(spot, up, down, rate), prices is not null);

            if (prices is not null)
            {
                Assert.Equal(AssetPricing.RiskNeutralProbability(up, down, rate) / (1 + rate), prices[0], 1e-7);
                Assert.Equal(1 / (1 + rate), prices.Sum(), 1e-9);
            }
        }
    }
}
