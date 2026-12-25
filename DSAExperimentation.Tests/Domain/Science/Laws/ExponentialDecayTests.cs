using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class ExponentialDecayTests
{
    private static readonly Quantity<Rate, double> PerSecond = 1.0 * Units.Hertz;

    [Fact]
    public void Remaining_AfterOneHalfLife_IsHalf()
    {
        // A drug, a sample of nuclei, organic matter in a river and a reaction, each after the time in which half of it goes.
        Assert.Equal(500.0, 1000.0 * ExponentialDecay.Remaining(ExponentialDecay.RateOf(2.0 * Units.Hour), 2.0 * Units.Hour), 12);
        Assert.Equal(50.0, 100.0 * ExponentialDecay.Remaining(ExponentialDecay.RateOf(10.0 * Units.Second), 10.0 * Units.Second), 12);
        Assert.Equal(50.0, 100.0 * ExponentialDecay.Remaining(PerSecond, Math.Log(2.0) * Units.Second), 9);
        Assert.Equal(0.5, ExponentialDecay.Remaining(2.0 * PerSecond, ExponentialDecay.HalfLife(2.0 * PerSecond)), 12);
    }

    [Fact]
    public void Remaining_AlongALengthOrATime_IsTheSameLaw()
    {
        Assert.Equal(Math.Exp(-2.0), ExponentialDecay.Remaining(PerSecond, 2.0 * Units.Second), 12);
        Assert.Equal(Math.Exp(-1.0), ExponentialDecay.Remaining(1.0 / Units.Metre, Units.Metre), 12);
        Assert.Equal(Math.Exp(-1.0), ExponentialDecay.Remaining(1.0 / Units.Centimetre, 0.01 * Units.Metre), 12);
    }

    [Fact]
    public void Remaining_ANegativeRateOrTime_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ExponentialDecay.Remaining(-PerSecond, Units.Second));
        Assert.Throws<ArgumentOutOfRangeException>(() => ExponentialDecay.Remaining(PerSecond, -Units.Second));
        Assert.Throws<ArgumentOutOfRangeException>(() => ExponentialDecay.RateOf(0.0 * Units.Second));
        Assert.Throws<ArgumentOutOfRangeException>(() => ExponentialDecay.HalfLife(0.0 * PerSecond));
    }

    [Fact]
    public void RateOf_AHalfLife_GivesTheActivity()
    {
        Assert.Equal(Math.Log(2.0) * 10.0, 100.0 * ExponentialDecay.RateOf(10.0 * Units.Second) / PerSecond, 12);
        Assert.Equal(Math.Log(2.0) / 2.0, ExponentialDecay.HalfLife(2.0 * PerSecond) / Units.Second, 12);
    }

    [Fact]
    public void Toward_ALevel_LosesTheDistanceToIt()
    {
        Assert.Equal(25.0, ExponentialDecay.Toward(10.0 * Units.Kelvin, 30.0 * Units.Kelvin, 0.25) / Units.Kelvin, 12);
        Assert.Equal(10.0, ExponentialDecay.Toward(10.0 * Units.Kelvin, 30.0 * Units.Kelvin, 1.0) / Units.Kelvin, 12);
    }
}
