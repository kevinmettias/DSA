using DSAExperimentation.Transformations.RealFunctions.Extrema;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Extrema;

public sealed class GoldenSectionTests
{
    private const int PlaceDigits = 6;
    private const int ValueDigits = 12;

    [Theory]
    [InlineData(0.0, 10.0, 3.0)]
    [InlineData(-4.0, 3.5, 3.0)]
    [InlineData(4.0, 9.0, 4.0)]
    [InlineData(-9.0, 2.0, 2.0)]
    public void Between_AFunctionWithOnePeak_FindsItAlsoAtAnEnd(double lower, double upper, double expected)
    {
        var peak = GoldenSection.Between(place => 7 - ((place - 3) * (place - 3)), lower, upper);

        Assert.Equal(expected, peak.Place, PlaceDigits);
        Assert.Equal(7 - ((expected - 3) * (expected - 3)), peak.Value, ValueDigits);
    }

    [Fact]
    public void Between_ACorner_IsFoundAsWellAsASmoothPeak() =>
        Assert.Equal(0.3, GoldenSection.Between(place => -Math.Abs(place - 0.3), -1, 1).Place, ValueDigits);

    [Theory]
    [InlineData(1.0, 1.0)]
    [InlineData(2.0, 1.0)]
    [InlineData(double.NaN, 1.0)]
    [InlineData(0.0, double.PositiveInfinity)]
    public void Between_NoInterval_IsRefused(double lower, double upper) =>
        Assert.Throws<ArgumentException>(() => GoldenSection.Between(place => place, lower, upper));

    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(1e6, 0.0)]
    [InlineData(-1e6, 0.0)]
    [InlineData(5.0, 1000.0)]
    public void OfConcave_APeakOnEitherSideOfTheStart_IsFound(double at, double start)
    {
        var peak = GoldenSection.OfConcave(place => 2 - Math.Abs(place - at), start);

        Assert.Equal(at, peak.Place, PlaceDigits);
        Assert.Equal(2, peak.Value, PlaceDigits);
    }

    // The function is defined only between -1/8 and 1/8, so every probe but the start is outside at first.
    [Fact]
    public void OfConcave_ANarrowDomain_IsNotLost()
    {
        var peak = GoldenSection.OfConcave(
            place => Math.Abs(place) <= 0.125 ? -(place - 0.1) * (place - 0.1) : double.NegativeInfinity);

        Assert.Equal(0.1, peak.Place, PlaceDigits);
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(-1.0)]
    public void OfConcave_AFunctionThatRisesWithoutEnd_HasItsPeakAtInfinity(double slope)
    {
        var peak = GoldenSection.OfConcave(place => slope * place);

        Assert.Equal(slope * double.PositiveInfinity, peak.Place);
        Assert.Equal(double.PositiveInfinity, peak.Value);
    }

    [Fact]
    public void OfConcave_AStartOutsideTheDomain_IsRefused() =>
        Assert.Throws<ArgumentException>(() => GoldenSection.OfConcave(_ => double.NegativeInfinity));
}
