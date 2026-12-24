using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// Whatever people buy, they pay for with what they sell, so at any prices the excess demands, each times its price, add up to 0
// (Walras' law). So some good that is not free is not wanted beyond its supply. With that good as the label of the prices, there is
// a small cell with a corner for every good at which its supply is enough. If the demands are continuous, no good is wanted much
// beyond its supply anywhere near. That is how Arrow and Debreu's theorem, that prices clearing all markets exist, turns into a
// search (Scarf 1967).
/// <summary>Prices that clear all markets, for any traders whose demand is continuous.</summary>
public static class MarketClearing
{
    /// <summary>Finds prices at which no good is wanted much beyond its supply.</summary>
    /// <param name="excessDemand">
    /// How much more of each good is wanted than there is, at given prices. It must obey Walras' law, and may be endless for a good
    /// that is free.
    /// </param>
    /// <param name="goods">The number of goods.</param>
    /// <param name="grid">Into how many parts the range of each price is cut. The markets are cleared better the larger this is.</param>
    /// <returns>A price for each good; the prices add up to 1.</returns>
    public static double[] PricesNear(Func<IReadOnlyList<double>, IReadOnlyList<double>> excessDemand, int goods, int grid)
    {
        ArgumentNullException.ThrowIfNull(excessDemand);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(goods);

        return BrouwerFixedPoint.Middle(
            SpernerLabeling.CompleteCell(goods - 1, grid, prices =>
            {
                var excess = excessDemand([.. prices.Select(price => price / (double)grid)]);

                return Enumerable.Range(0, goods).Where(good => prices[good] > 0).MinBy(good => excess[good]);
            }),
            grid);
    }
}
