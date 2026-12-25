using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Numbers.ComplexNumbers;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class AlternatingCurrentsTests
{
    [Fact]
    public void SeriesImpedance_AtAnImaginaryRate_IsTheUsualComplexOne()
    {
        var impedance = AlternatingCurrents.SeriesImpedance<Complex>(new(10.0), new(0.0), new(0.5), new(2.0 * Complex.ImaginaryOne));

        Assert.Equal(10.0, impedance.Value.Real, 12);
        Assert.Equal(-1.0, impedance.Value.Imaginary, 12);
    }

    // At the rate at which the coil and the capacitor swing by themselves only the resistor is left.
    [Fact]
    public void SeriesImpedance_AtResonance_IsTheResistance()
    {
        var (coil, capacitor) = (0.2 * Units.Henry, 0.05 * Units.Farad);
        var rate = HarmonicMotion.RateOf(1.0 / (coil * capacitor));

        var impedance = AlternatingCurrents.SeriesImpedance<Complex>(
            new(3.0), new(coil.Value), new(capacitor.Value), new(rate.Value * Complex.ImaginaryOne));

        Assert.Equal(3.0, impedance.Value.Real, 12);
        Assert.Equal(0.0, impedance.Value.Imaginary, 12);
    }

    [Fact]
    public void SeriesImpedance_WithRealNumbers_AnswersACurrentThatGrows()
    {
        Assert.Equal(4.5, AlternatingCurrents.SeriesImpedance(Units.Ohm, 1.5 * Units.Henry, Units.Farad, 2.0 * Units.Hertz) / Units.Ohm, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => AlternatingCurrents.SeriesImpedance(Units.Ohm, Units.Henry, Units.Farad, 0.0 * Units.Hertz));
    }

    [Fact]
    public void PowerTransfer_OverALine_GrowsWithTheLag()
    {
        Assert.Equal(0.5, AlternatingCurrents.PowerTransfer(Units.Volt, Units.Volt, Units.Ohm, 30.0 * Units.Degree) / Units.Watt, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => AlternatingCurrents.PowerTransfer(Units.Volt, Units.Volt, 0.0 * Units.Ohm, default));
    }

    [Fact]
    public void PathLossInDecibels_AcrossARoom_IsFortyDecibelsForAMetre()
    {
        Assert.InRange(AlternatingCurrents.PathLossInDecibels(Units.Metre, 2.4e9 * Units.Hertz), 40.0, 40.1);
        Assert.Equal(
            20.0,
            AlternatingCurrents.PathLossInDecibels(10.0 * Units.Metre, Units.Hertz) - AlternatingCurrents.PathLossInDecibels(Units.Metre, Units.Hertz),
            9);
    }
}
