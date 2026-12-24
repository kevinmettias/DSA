using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class WalrasianEquilibriumTests
{
    private static readonly Rational Half = new(1, 2);

    // One trader brings the only unit of the first good and the other four of the second, and both spend half on each.
    // At price 4 both have the same income.
    private static readonly CobbDouglasTrader[] Two = [new([1, 0], [Half, Half]), new([0, 4], [Half, Half])];

    [Fact]
    public void WalrasianEquilibrium_ClearsMarkets()
    {
        var prices = WalrasianEquilibrium.Prices(Two);

        Assert.Equal([4, 1], prices);
        Assert.Equal([[Half, 2], [Half, 2]], WalrasianEquilibrium.Demand(Two, prices));
        Assert.Equal([0, 0], WalrasianEquilibrium.ExcessDemand(Two, prices));
    }

    // Each of three traders sells one good and buys only the next, twice as much of the last as of the others: all three
    // incomes have to be equal, so the good of which there is twice as much costs half.
    [Fact]
    public void ARingOfTraders_PassesOneIncomeRound()
    {
        CobbDouglasTrader[] ring = [new([1, 0, 0], [0, 1, 0]), new([0, 1, 0], [0, 0, 1]), new([0, 0, 2], [1, 0, 0])];

        Assert.Equal([2, 2, 1], WalrasianEquilibrium.Prices(ring));
    }

    [Fact]
    public void RandomEconomies_ClearAndObeyTheLawOfWalras()
    {
        var random = new Random(6);
        for (var trial = 0; trial < 40; trial++)
        {
            var goods = random.Next(2, 5);
            CobbDouglasTrader[] traders = [.. Enumerable.Range(0, random.Next(2, 6)).Select(_ =>
            {
                var weights = Enumerable.Range(0, goods).Select(_ => random.Next(1, 10)).ToArray();
                return new CobbDouglasTrader(
                    [.. Enumerable.Range(0, goods).Select(_ => (Rational)random.Next(1, 20))],
                    [.. weights.Select(weight => new Rational(weight, weights.Sum()))]);
            })];
            var prices = WalrasianEquilibrium.Prices(traders);
            Rational[] others = [.. Enumerable.Range(0, goods).Select(_ => (Rational)random.Next(1, 9))];

            Assert.All(WalrasianEquilibrium.ExcessDemand(traders, prices), excess => Assert.Equal(0, excess.Sign));
            Assert.Equal(prices, WalrasianEquilibrium.Adjust(traders, prices));
            Assert.Equal(Rational.Identity, WalrasianEquilibrium.ExcessDemand(traders, others)
                .Zip(others, (excess, price) => excess * price).Aggregate((sum, term) => sum + term));
        }
    }

    // The adjustment of prices is increasing, so from 0 it climbs, never past the equilibrium, and comes as near as you like.
    [Fact]
    public void AdjustedPrices_ClimbFromNothingToTheEquilibrium()
    {
        CobbDouglasTrader[] traders =
            [new([3, 0, 1], [Half, Half, 0]), new([0, 5, 0], [new(1, 3), new(1, 3), new(1, 3)]), new([1, 1, 2], [new(1, 4), 0, new(3, 4)])];
        var equilibrium = WalrasianEquilibrium.Prices(traders);
        Rational[] prices = [0, 0, 1];

        for (var step = 0; step < 60; step++)
        {
            var next = WalrasianEquilibrium.Adjust(traders, prices);
            Assert.All(next.Zip(prices), pair => Assert.True(pair.First >= pair.Second));
            Assert.All(next.Zip(equilibrium), pair => Assert.True(pair.First <= pair.Second));
            prices = next;
        }

        Assert.All(prices.Zip(equilibrium), pair => Assert.True(pair.Second - pair.First < new Rational(1, 1_000)));
    }

    // The same market in whole units, for the test by listing every allocation: it is an equilibrium, and so it is efficient.
    [Fact]
    public void WholeUnits_AreAnEquilibriumByEnumerationToo()
    {
        CobbDouglasTrader[] traders = [new([2, 0], [Half, Half]), new([0, 8], [Half, Half])];
        var economy = new ExchangeEconomy([[2, 0], [0, 8]], (_, bundle) => bundle[0] * bundle[1]);

        Assert.Equal([4, 1], WalrasianEquilibrium.Prices(traders));
        Assert.Equal([[1, 4], [1, 4]], WalrasianEquilibrium.Demand(traders, [4, 1]));
        Assert.True(economy.IsEquilibrium([4, 1], [[1, 4], [1, 4]]));
        Assert.True(economy.IsEfficient([[1, 4], [1, 4]]));
    }

    [Fact]
    public void SeparateMarkets_HaveNoCommonPrices()
    {
        Assert.Throws<InvalidOperationException>(() => WalrasianEquilibrium.Prices([new([1, 0], [1, 0]), new([0, 1], [0, 1])]));
        Assert.Throws<ArgumentException>(() => WalrasianEquilibrium.Prices([new([1, 0], [Half, Half])]));
        Assert.Throws<ArgumentException>(() => WalrasianEquilibrium.Prices([new([1, 1], [Half, 1])]));
    }
}
