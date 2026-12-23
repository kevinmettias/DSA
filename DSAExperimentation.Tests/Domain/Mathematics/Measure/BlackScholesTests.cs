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
}
