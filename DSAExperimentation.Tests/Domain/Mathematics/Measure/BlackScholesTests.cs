using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class BlackScholesTests
{
    [Fact]
    public void BlackScholes_MatchesKnownAtmPricesAndPutCallParity()
    {
        Assert.Equal(0.5, BlackScholes.NormalCdf(0), 8);
        Assert.InRange(BlackScholes.NormalCdf(1.96), 0.974, 0.976);

        var call = BlackScholes.Call(100, 100, 0.05, 0.2, 1.0);
        var put = BlackScholes.Put(100, 100, 0.05, 0.2, 1.0);
        Assert.InRange(call, 10.4, 10.5);
        Assert.InRange(put, 5.5, 5.65);
        Assert.Equal(0, call - put - (100 - (100 * Math.Exp(-0.05))), 3);
    }

    // Reference values of the normal distribution to more digits than a rational approximation gives.
    [Theory]
    [InlineData(1.0, 0.84134474606854293)]
    [InlineData(1.96, 0.97500210485177952)]
    [InlineData(-3.0, 1.3498980316300945e-3)]
    [InlineData(-6.0, 9.8658764503769814e-10)]
    [InlineData(-10.0, 7.6198530241605261e-24)]
    public void NormalCdf_IsAccurateAlsoInTheTail(double value, double expected) =>
        Assert.Equal(1.0, BlackScholes.NormalCdf(value) / expected, 12);
}
