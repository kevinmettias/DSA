using DSAExperimentation.Algorithms.Sequences.Statistics;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Statistics;

public sealed class SampleQuantileTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.25, 1.75)]
    [InlineData(0.5, 2.5)]
    [InlineData(1, 4)]
    public void Of_LiesOnALineBetweenTheNearestTwo(double share, double expected) =>
        Assert.Equal(expected, SampleQuantile.Of([3, 1, 4, 2], share), 14);

    [Fact]
    public void Of_RefusesNoSamplesAndNoShare()
    {
        Assert.Equal(7, SampleQuantile.Of([7], 0.3));
        Assert.Throws<ArgumentException>(() => SampleQuantile.Of([], 0.5));
        Assert.Throws<ArgumentException>(() => SampleQuantile.Of([1], 1.5));
        Assert.Throws<ArgumentException>(() => SampleQuantile.Of([1], double.NaN));
    }
}
