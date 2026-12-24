using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class EnvelopeCorollariesTests
{
    // Making √(xy) = 2 at prices (1, 4) costs least at x = 4, y = 1, and the least cost is 4√(p·q) in general.
    [Fact]
    public void ShephardDemand_IsTheCheapestBundle()
    {
        var demand = EnvelopeCorollaries.ShephardDemand(prices => 4 * Math.Sqrt(prices[0] * prices[1]), [1, 4]);

        AssertClose([4, 1], demand);
        Assert.All(
            Enumerable.Range(1, 400).Select(step => step / 20.0),
            x => Assert.True(x + (4 * (4 / x)) >= demand[0] + (4 * demand[1]) - 1e-6));
    }

    // Output √x sold at 4 with input at 1: the profit 4√x − x is greatest at x = 4, making 2. In general it is p²/(4w).
    [Fact]
    public void HotellingSupply_IsTheMostProfitablePlan()
    {
        var plan = EnvelopeCorollaries.HotellingSupply(prices => prices[0] * prices[0] / (4 * prices[1]), [4, 1]);

        AssertClose([2, -4], plan);
        Assert.All(
            Enumerable.Range(0, 200).Select(step => step / 10.0),
            x => Assert.True((4 * Math.Sqrt(x)) - x <= (4 * plan[0]) + plan[1] + 1e-6));
    }

    // The utility ¼ ln x + ¾ ln y spends a quarter of the income on x and the rest on y.
    [Fact]
    public void RoyDemand_IsTheBestAffordableBundle() =>
        AssertClose(
            [5, 25],
            EnvelopeCorollaries.RoyDemand(
                (prices, income) => (0.25 * Math.Log(0.25 * income / prices[0])) + (0.75 * Math.Log(0.75 * income / prices[1])),
                [5, 3],
                100));

    [Fact]
    public void Prices_MustBePositive() =>
        Assert.Throws<ArgumentException>(() => EnvelopeCorollaries.ShephardDemand(prices => prices[0], [0]));

    private static void AssertClose(double[] expected, double[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 5));
    }
}
