using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class SeriesSumTests
{
    [Fact]
    public void Of_TwoEqualSprings_IsHalfAsStiff()
    {
        var spring = 2.0 * (Units.Newton / Units.Metre);

        Assert.Equal(1.0, SeriesSum.Of(spring, spring) / (Units.Newton / Units.Metre), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => SeriesSum.Of(spring, 0.0 * spring));
    }

    [Fact]
    public void Other_OfAFocalLength_IsTheDistanceOfTheImage()
    {
        var image = SeriesSum.Other(10.0 * Units.Metre, 20.0 * Units.Metre);

        Assert.Equal(20.0, image / Units.Metre, 12);
        Assert.Equal(-1.0, -image / (20.0 * Units.Metre), 12);
        Assert.True(SeriesSum.Other(10.0 * Units.Metre, 5.0 * Units.Metre) < 0.0 * Units.Metre);
        Assert.True(double.IsInfinity(SeriesSum.Other(10.0 * Units.Metre, 10.0 * Units.Metre) / Units.Metre));
    }

    [Theory]
    [InlineData(3.0, 7.0)]
    [InlineData(0.5, 40.0)]
    public void Other_OfTheWholeAndTheFirst_GivesTheSecondBack(double first, double second)
    {
        var whole = SeriesSum.Of(first * Units.Metre, second * Units.Metre);

        Assert.Equal(second, SeriesSum.Other(whole, first * Units.Metre) / Units.Metre, 9);
    }
}
