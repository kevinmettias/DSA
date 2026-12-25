using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class LeverTests
{
    [Fact]
    public void ShareOfSecond_OfALoadOnABeam_IsWhatTheFarSupportCarries()
    {
        var load = 10.0 * Units.Newton;
        var share = Lever.ShareOfSecond(2.0 * Units.Metre, 0.0 * Units.Metre, 4.0 * Units.Metre);

        Assert.Equal(5.0, share * load / Units.Newton, 12);
        Assert.Equal(5.0, (1.0 - share) * load / Units.Newton, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => Lever.ShareOfSecond(5.0 * Units.Metre, 0.0 * Units.Metre, 4.0 * Units.Metre));
    }

    [Fact]
    public void ShareOfSecond_OfAMelt_IsTheSolidPart()
    {
        Assert.Equal(0.5, Lever.ShareOfSecond(0.4, 0.2, 0.6), 12);
        Assert.Equal(0.75, Lever.ShareOfSecond(0.3, 0.6, 0.2), 12);
        Assert.Throws<ArgumentException>(() => Lever.ShareOfSecond(0.4, 0.4, 0.4));
    }

    [Fact]
    public void Mixture_OfTwoStreams_LiesWhereTheyBalance()
    {
        var flow = Units.Litre / Units.Second;

        Assert.Equal(15.0, Lever.Mixture(flow, 10.0 * Units.Millimolar, flow, 20.0 * Units.Millimolar) / Units.Millimolar, 12);
        Assert.Throws<ArgumentException>(() => Lever.Mixture(0.0 * flow, Units.Millimolar, 0.0 * flow, Units.Millimolar));
    }

    [Theory]
    [InlineData(1.0, 3.0)]
    [InlineData(5.0, 0.0)]
    [InlineData(0.2, 0.7)]
    public void ShareOfSecond_OfAMixture_GivesTheWeightsBack(double first, double second)
    {
        var mixture = Lever.Mixture(first * Units.Litre, 10.0 * Units.Kelvin, second * Units.Litre, 90.0 * Units.Kelvin);

        Assert.Equal(second / (first + second), Lever.ShareOfSecond(mixture, 10.0 * Units.Kelvin, 90.0 * Units.Kelvin), 12);
    }
}
