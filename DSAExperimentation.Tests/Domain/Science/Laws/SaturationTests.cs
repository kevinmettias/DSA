using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class SaturationTests
{
    [Fact]
    public void Share_OfAnEnzyme_IsHalfAtTheHalfAmount()
    {
        Assert.Equal(5.0, 10.0 * Saturation.Share(2.0 * Units.Millimolar, 2.0 * Units.Millimolar), 12);
        Assert.Equal(6.0, 10.0 * Saturation.Share(3.0 * Units.Millimolar, 2.0 * Units.Millimolar), 12);
    }

    [Fact]
    public void Share_OfAStirredTank_IsWhatReactsBeforeItLeaves()
    {
        Assert.Equal(0.5, Saturation.Share(Units.Second, 1.0 / Units.Hertz), 12);
        Assert.Equal(0.0, Saturation.Share(0.0 * Units.Second, 1.0 / Units.Hertz));
    }

    [Fact]
    public void Share_OfARepressor_SwitchesAGeneOffSteeply()
    {
        Assert.Equal(1.0, 2.0 * (1.0 - Saturation.Share(Units.Millimolar, Units.Millimolar, 2.0)), 12);
        Assert.Equal(2.0 / 101.0, 2.0 * (1.0 - Saturation.Share(10.0 * Units.Millimolar, Units.Millimolar, 2.0)), 12);
    }

    [Fact]
    public void Share_OfNothingToHoldIt_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Saturation.Share(Units.Millimolar, 0.0 * Units.Millimolar));
        Assert.Throws<ArgumentOutOfRangeException>(() => Saturation.Share(-Units.Millimolar, Units.Millimolar));
    }

    [Fact]
    public void HalfAgainst_ARivalAtItsOwnHalf_IsTwiceAsMuch() =>
        Assert.Equal(4.0, Saturation.HalfAgainst(2.0 * Units.Millimolar, Units.Millimolar, Units.Millimolar) / Units.Millimolar, 12);
}
