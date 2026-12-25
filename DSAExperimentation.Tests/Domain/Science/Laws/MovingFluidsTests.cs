using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class MovingFluidsTests
{
    private static readonly Quantity<Density, double> Thin = Units.Kilogram / Units.CubicMetre;

    [Fact]
    public void ForceOn_AWing_IsThePressureOfTheStreamOnItsArea()
    {
        Assert.Equal(50.0, MovingFluids.DynamicPressure(Thin, 10.0 * Units.MetrePerSecond) / Units.Pascal, 12);
        Assert.Equal(600.0, MovingFluids.ForceOn(1.2 * Thin, 10.0 * Units.MetrePerSecond, 10.0 * Units.SquareMetre, 1.0) / Units.Newton, 12);
        Assert.Equal(
            0.5 * 1.225 * 100 * 20 * 0.5,
            MovingFluids.ForceOn(1.225 * Thin, 10.0 * Units.MetrePerSecond, 20.0 * Units.SquareMetre, 0.5) / Units.Newton,
            9);
    }

    [Fact]
    public void ThinWingLift_AtAnAngle_GrowsByAWholeTurnForEachRadian()
    {
        Assert.Equal(2 * Math.PI, MovingFluids.LiftSlope, 12);
        Assert.Equal(Math.PI / 2, MovingFluids.ThinWingLift(0.25 * Units.Radian), 12);
    }

    [Fact]
    public void ReynoldsNumber_OfAStream_ComparesMotionWithFriction() => Assert.Equal(
        1000.0, MovingFluids.ReynoldsNumber(Thin, 10.0 * Units.MetrePerSecond, Units.Metre, 0.01 * (Units.Pascal * Units.Second)), 12);

    [Fact]
    public void PlumeDensity_OnTheGround_IsLessBelowAHighChimney()
    {
        var emission = Units.Kilogram / Units.Second;

        var ground = MovingFluids.PlumeDensity(emission, Units.MetrePerSecond, Units.Metre, Units.Metre, 0.0 * Units.Metre);
        var elevated = MovingFluids.PlumeDensity(emission, Units.MetrePerSecond, Units.Metre, Units.Metre, Units.Metre);

        Assert.Equal(1.0 / Math.PI, ground / Thin, 12);
        Assert.Equal(Math.Exp(-0.5), elevated / ground, 12);
    }

    // Water of 1 mPa·s in a tube of 1 mm radius and 1 m length, by hand: π·10⁻¹² / (8·10⁻³·1).
    [Fact]
    public void PipeConductance_OfTwiceTheRadius_IsSixteenTimesAsMuch()
    {
        var (radius, water) = (0.1 * Units.Centimetre, 1e-3 * (Units.Pascal * Units.Second));
        var once = MovingFluids.PipeConductance(radius, Units.Metre, water);

        Assert.Equal(1.0, once / (3.926990816987e-10 * (Units.CubicMetre / Units.Second / Units.Pascal)), 10);
        Assert.Equal(16.0, MovingFluids.PipeConductance(2.0 * radius, Units.Metre, water) / once, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => MovingFluids.PipeConductance(radius, default, water));
    }
}
