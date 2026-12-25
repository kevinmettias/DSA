using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Values.Numbers;

public sealed class UnitIntervalTests
{
    private static readonly double[] Numbers = [0.0, double.Epsilon, 0.1, 1.0 / 3.0, 0.5, 0.7, Math.BitDecrement(1.0), 1.0];

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(1.0000001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void UnitInterval_OutsideZeroToOne_IsRefused(double value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnitInterval(value));

    [Fact]
    public void UnitInterval_ByDefault_IsZero()
    {
        Assert.Equal(UnitInterval.Zero, default);
        Assert.Equal(0.0, UnitInterval.Zero.Value);
        Assert.Equal(1.0, UnitInterval.One.Value);
    }

    // The constructor refuses whatever leaves the interval, so forming each result is the check that rounding never does it.
    [Fact]
    public void ProductsComplementsAndMixtures_OfAnyNumbers_StayWithinTheInterval()
    {
        foreach (var (one, other, third) in from a in Numbers from b in Numbers from c in Numbers select (new UnitInterval(a), new UnitInterval(b), new UnitInterval(c)))
        {
            Assert.Equal(one.Value * other.Value, (one * other).Value);
            Assert.Equal(1.0 - one.Value, one.Complement.Value);

            var mixture = one.Mixture(other, third);
            Assert.Equal((one.Value * other.Value) + ((1.0 - one.Value) * third.Value), mixture.Value, 1e-15);
        }
    }

    [Fact]
    public void Mixture_WhenTheEventIsCertain_IsTheChanceThatGoesWithIt()
    {
        var (whenItDoes, whenItDoesNot) = (new UnitInterval(0.3), new UnitInterval(0.8));

        Assert.Equal(whenItDoes, UnitInterval.One.Mixture(whenItDoes, whenItDoesNot));
        Assert.Equal(whenItDoesNot, UnitInterval.Zero.Mixture(whenItDoes, whenItDoesNot));
        Assert.Equal(0.7, new UnitInterval(0.2).Mixture(whenItDoes, whenItDoesNot).Value, 15);
    }

    [Fact]
    public void Share_OfAPart_IsItsQuotientByTheWhole()
    {
        Assert.Equal(0.25, UnitInterval.Share(1, 4).Value);
        Assert.Equal(1.0, UnitInterval.Share(0.1 + 0.2, 0.1 + 0.2).Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitInterval.Share(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitInterval.Share(5, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitInterval.Share(-1, 4));
    }

    [Fact]
    public void RequireInside_AtEitherEnd_Refuses()
    {
        Assert.Equal(0.5, new UnitInterval(0.5).RequireInside("chance").Value);
        Assert.Equal("chance", Assert.Throws<ArgumentOutOfRangeException>(() => UnitInterval.Zero.RequireInside("chance")).ParamName);
        Assert.Equal("chance", Assert.Throws<ArgumentOutOfRangeException>(() => UnitInterval.One.RequireInside("chance")).ParamName);
    }

    [Fact]
    public void CompareTo_OrdersAsTheNumbersDo() =>
        Assert.Equal(Numbers, Numbers.Reverse().Select(number => new UnitInterval(number)).Order().Select(number => number.Value));
}
