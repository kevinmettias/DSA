using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class DualitySpineTests
{
    private static readonly double[] Quarters = [.. Enumerable.Range(0, 41).Select(step => step / 4.0)];

    private static readonly double[][] Bundles =
        [.. from x in Enumerable.Range(0, 7) from y in Enumerable.Range(0, 7) select new double[] { x, y }];

    // The cost q²/2 and the profit p²/2 are each other's conjugate.
    [Fact]
    public void ConvexCost_IsRecoveredFromItsProfits()
    {
        Assert.Equal(2.0, Profit(2.0), 12);
        Assert.Equal(4.5, Profit(3.0), 12);
        Assert.All(Quarters, quantity =>
            Assert.Equal(quantity * quantity / 2, DualitySpine.CostFromProfit(Profit, quantity, Quarters), 12));

        static double Profit(double price) => DualitySpine.ProfitFromCost(quantity => quantity * quantity / 2, price, Quarters);
    }

    // Costs 0, 5 and 6 for 0, 1 and 2 units: no price makes one unit best, so prices only reveal the chord's 3.
    [Fact]
    public void CostThatIsNotConvex_IsRecoveredAsItsConvexHull()
    {
        double[] costs = [0, 5, 6];

        Assert.Equal(0.0, Recovered(0), 12);
        Assert.Equal(3.0, Recovered(1), 12);
        Assert.Equal(6.0, Recovered(2), 12);

        double Recovered(double quantity) => DualitySpine.CostFromProfit(
            price => DualitySpine.ProfitFromCost(units => costs[(int)units], price, [0, 1, 2]), quantity, Quarters);
    }

    // Goods used in pairs at prices 3 and 2: a pair costs 5, so 10 buys two of them and 14 no more.
    [Fact]
    public void ExpenditureAndUtility_InvertEachOther()
    {
        double[] prices = [3, 2];

        Assert.Equal(10.0, DualitySpine.Expenditure(Pairs, 2, prices, Bundles), 12);
        Assert.Equal(2.0, DualitySpine.IndirectUtility(Pairs, 10, prices, Bundles), 12);
        Assert.Equal(2.0, DualitySpine.IndirectUtility(Pairs, 14, prices, Bundles), 12);
        Assert.All(Enumerable.Range(0, 7), pairs => Assert.Equal(
            pairs,
            DualitySpine.IndirectUtility(Pairs, DualitySpine.Expenditure(Pairs, pairs, prices, Bundles), prices, Bundles)));
        Assert.Equal(double.PositiveInfinity, DualitySpine.Expenditure(Pairs, 99, prices, Bundles));

        static double Pairs(double[] bundle) => Math.Min(bundle[0], bundle[1]);
    }

    [Fact]
    public void SupportFunction_IsTheFarthestPointInADirection()
    {
        double[][] triangle = [[0, 0], [3, 0], [0, 2]];
        double[][] cross = [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]];

        Assert.Equal(3.0, DualitySpine.SupportFunction(triangle, [1, 1]));
        Assert.Equal(4.0, DualitySpine.SupportFunction(triangle, [1, 2]));
        Assert.Equal(0.0, DualitySpine.SupportFunction(triangle, [-1, -1]));
        Assert.Equal(7.0, DualitySpine.SupportFunction(cross, [2, -7, 3]));
        Assert.Throws<ArgumentException>(() => DualitySpine.SupportFunction(triangle, [1, 2, 3]));
    }
}
