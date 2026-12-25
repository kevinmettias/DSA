using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class HarmonicMotionTests
{
    [Fact]
    public void Period_OfAMassOnASpring_IsAWholeTurn()
    {
        var stiffness = Units.Newton / Units.Metre;

        Assert.Equal(2.0 * Math.PI, HarmonicMotion.Period(stiffness / Units.Kilogram) / Units.Second, 12);
        Assert.Equal(2.0, HarmonicMotion.RateOf(4.0 * stiffness / Units.Kilogram) / Units.Hertz, 12);
    }

    [Fact]
    public void RateOf_ACoilAndACapacitor_IsTheSameLaw() =>
        Assert.Equal(1.0, HarmonicMotion.RateOf(1.0 / (Units.Henry * Units.Farad)) / Units.Hertz, 12);

    [Fact]
    public void DampingRatio_OfAMassOnASpring_ComparesWithTheLeastThatStopsSwinging()
    {
        var (stiffness, damping) = (4.0 * (Units.Newton / Units.Metre), Units.Newton / Units.MetrePerSecond);

        Assert.Equal(0.25, HarmonicMotion.DampingRatio(damping, stiffness, Units.Kilogram), 12);
        Assert.Equal(
            -3.0,
            HarmonicMotion.AccelerationAt(Units.Metre, 2.0 * Units.MetrePerSecond, stiffness, damping, 2.0 * Units.Kilogram) / (Units.MetrePerSecond / Units.Second),
            12);
    }

    [Fact]
    public void RateOf_APushAway_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => HarmonicMotion.RateOf(-1.0 / (Units.Henry * Units.Farad)));
}
