using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class WaveAnglesTests
{
    [Fact]
    public void Interference_OfAGratingASlitAndACrystal_IsOneLaw()
    {
        Assert.Equal(30.0, WaveAngles.Interference(0.5 * Units.Metre, Units.Metre) / Units.Degree, 12);
        Assert.Equal(0.0, WaveAngles.Interference(0.5 * Units.Metre, Units.Metre, 0) / Units.Degree, 12);
        Assert.Equal(90.0, WaveAngles.Interference(0.5 * Units.Metre, Units.Metre, 2) / Units.Degree, 12);
        Assert.Equal(30.0, WaveAngles.CrystalReflection(Units.Metre, Units.Metre) / Units.Degree, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => WaveAngles.CrystalReflection(3.0 * Units.Metre, Units.Metre));
    }

    [Fact]
    public void Refraction_IntoAnotherMedium_BendsTheWave()
    {
        Assert.Equal(30.0, WaveAngles.Refraction(1.0, 30.0 * Units.Degree, 1.0) / Units.Degree, 12);
        Assert.Equal(Math.Asin(1.0 / 1.5), WaveAngles.CriticalAngle(1.5, 1.0) / Units.Radian, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => WaveAngles.Refraction(1.5, 60.0 * Units.Degree, 1.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => WaveAngles.CriticalAngle(1.0, 1.5));
    }

    [Fact]
    public void LineSpacingAndResolution_OfVisibleLight_AreWhatIsSeen()
    {
        Assert.Equal(1.0e-3, WaveAngles.LineSpacing(500.0 * Units.Nanometre, 1.0e-3 * Units.Metre, 2.0 * Units.Metre) / Units.Metre, 15);
        Assert.Equal(1.22e-3, WaveAngles.Resolution(1.0e-3 * Units.Metre, Units.Metre) / Units.Radian, 12);
    }
}
