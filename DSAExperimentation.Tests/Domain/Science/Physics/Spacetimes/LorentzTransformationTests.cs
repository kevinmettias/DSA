using DSAExperimentation.Domain.Science.Physics.Spacetimes;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;
using static DSAExperimentation.Domain.Science.Quantities.DefinedConstants;
using static DSAExperimentation.Domain.Science.Quantities.Units;

namespace DSAExperimentation.Tests.Domain.Science.Physics.Spacetimes;

// At 0.6 of the speed of light the factor is exactly 1.25. Lengths are given in light-seconds.
public sealed class LorentzTransformationTests
{
    private static readonly Quantity<Velocity, double> Moving = 0.6 * SpeedOfLight;

    private static readonly Quantity<Length, double> LightSecond = SpeedOfLight * Second;

    [Fact]
    public void LorentzFactor_AtSixTenthsOfLight_IsOneAndAQuarter()
    {
        Assert.Equal(1.25, LorentzTransformation.LorentzFactor(Moving), 12);
        Assert.Equal(1.25, LorentzTransformation.DilatedTime(Second, Moving) / Second, 12);
        Assert.Equal(0.8, LorentzTransformation.ContractedLength(Metre, Moving) / Metre, 12);
    }

    [Fact]
    public void LorentzFactor_AtTheSpeedOfLight_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LorentzTransformation.LorentzFactor(SpeedOfLight));

    [Fact]
    public void Transform_OfAnEvent_KeepsItsInterval()
    {
        var time = LorentzTransformation.TransformTime(2.0 * Second, LightSecond, Moving);
        var position = LorentzTransformation.TransformPosition(LightSecond, 2.0 * Second, Moving);

        Assert.Equal(1.75, time / Second, 12);
        Assert.Equal(-0.25, position / LightSecond, 12);
        Assert.Equal(
            1.0,
            LorentzTransformation.IntervalSquared(time, position) / LorentzTransformation.IntervalSquared(2.0 * Second, LightSecond),
            12);
    }

    [Fact]
    public void AddVelocities_OfTwoBelowLight_StaysBelowLight()
    {
        var sum = LorentzTransformation.AddVelocities(0.9 * SpeedOfLight, 0.9 * SpeedOfLight);

        Assert.Equal(1.8 / 1.81, sum / SpeedOfLight, 12);
        Assert.Equal(1.0, LorentzTransformation.AddVelocities(SpeedOfLight, Moving) / SpeedOfLight, 12);
    }
}
