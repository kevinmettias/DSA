using DSAExperimentation.Operations.Measures;

namespace DSAExperimentation.Tests.Operations.Measures;

public sealed class StandardNormalTests
{
    // Reference values of the normal distribution to more digits than a rational approximation gives.
    [Theory]
    [InlineData(0.0, 0.5)]
    [InlineData(1.0, 0.84134474606854293)]
    [InlineData(1.96, 0.97500210485177952)]
    [InlineData(-3.0, 1.3498980316300945e-3)]
    [InlineData(-6.0, 9.8658764503769814e-10)]
    [InlineData(-10.0, 7.6198530241605261e-24)]
    public void Cumulative_IsAccurateAlsoInTheTail(double value, double expected) =>
        Assert.Equal(1.0, StandardNormal.Cumulative(value) / expected, 12);

    [Theory]
    [InlineData(double.NegativeInfinity, 0.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    [InlineData(double.NaN, double.NaN)]
    public void Cumulative_AtTheEnds_IsTheLimit(double value, double expected) =>
        Assert.Equal(expected, StandardNormal.Cumulative(value));
}
