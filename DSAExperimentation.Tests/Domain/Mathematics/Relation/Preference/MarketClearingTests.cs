using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class MarketClearingTests
{
    // Traders who spend fixed shares of their income have exact prices, from linear equations.
    [Fact]
    public void PricesNear_ForTradersWithFixedShares_ComeToTheExactPrices()
    {
        const int Grid = 2000;
        var random = new Random(20261224);

        for (var round = 0; round < 10; round++)
        {
            var goods = random.Next(2, 5);
            CobbDouglasTrader[] traders = [.. Enumerable.Range(0, 3).Select(_ =>
            {
                var weights = Enumerable.Range(0, goods).Select(_ => random.Next(1, 6)).ToArray();

                return new CobbDouglasTrader(
                    [.. Enumerable.Range(0, goods).Select(_ => (Rational)random.Next(1, 9))],
                    [.. weights.Select(weight => new Rational(weight, weights.Sum()))]);
            })];
            double[] exact = [.. WalrasianEquilibrium.Prices(traders).Select(AsDouble)];

            var near = MarketClearing.PricesNear(
                prices => ExcessDemand([.. traders.Select(trader => (trader.Endowment.Select(AsDouble).ToArray(), trader.Shares.Select(AsDouble).ToArray()))], prices, 1),
                goods,
                Grid);

            Assert.All(near.Zip(exact), pair => Assert.Equal(pair.Second / exact.Sum(), pair.First, 10.0 / Grid));
        }

        static double AsDouble(Rational value) => (double)value.Numerator / (double)value.Denominator;
    }

    // Goods that go together, for which a dearer good is not replaced by another one. The prices of such an economy need not be the
    // end of any adjustment, but they exist.
    [Fact]
    public void PricesNear_ForGoodsThatGoTogether_ClearAllMarkets()
    {
        (double[], double[])[] traders =
        [
            ([5, 0, 1, 2], [0.1, 0.4, 0.3, 0.2]), ([0, 6, 1, 0], [0.5, 0.1, 0.1, 0.3]), ([1, 1, 4, 3], [0.2, 0.3, 0.4, 0.1]),
        ];

        foreach (var (grid, allowed) in ((int, double)[])[(200, 0.6), (5000, 0.024)])
        {
            var prices = MarketClearing.PricesNear(at => ExcessDemand(traders, at, 0.2), 4, grid);

            Assert.All(ExcessDemand(traders, prices, 0.2), excess => Assert.InRange(excess, -allowed, allowed));
        }
    }

    // Each trader wants the amounts that maximize Σ a^(1/s)·x^((s-1)/s), where s says how easily one good replaces another; for
    // s = 1 it spends the share a on each good. A free good is wanted without end.
    private static double[] ExcessDemand((double[] Endowment, double[] Weights)[] traders, IReadOnlyList<double> prices, double substitution)
    {
        var excess = new double[prices.Count];

        foreach (var (endowment, weights) in traders)
        {
            var income = endowment.Zip(prices, (amount, price) => amount * price).Sum();
            var scale = weights.Zip(prices, (weight, price) => weight * Math.Pow(price, 1 - substitution)).Sum();

            for (var good = 0; good < excess.Length; good++)
            {
                excess[good] += (weights[good] * Math.Pow(prices[good], -substitution) * income / scale) - endowment[good];
            }
        }

        return excess;
    }
}
