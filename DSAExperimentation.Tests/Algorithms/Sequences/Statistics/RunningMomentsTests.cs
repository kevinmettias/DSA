using DSAExperimentation.Algorithms.Sequences.Statistics;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Statistics;

public sealed class RunningMomentsTests
{
    // About their mean 5 these have squares that add up to 32, cubes to 42 and fourth powers to 356.
    [Fact]
    public void With_KeepsTheMomentsOfASmallSample()
    {
        var moments = Of([2, 4, 4, 4, 5, 5, 7, 9]);

        Assert.Equal(8, moments.Count);
        Assert.Equal(5, moments.Mean, 13);
        Assert.Equal(4, moments.Variance, 13);
        Assert.Equal(32.0 / 7, moments.SampleVariance, 13);
        Assert.Equal(42.0 / 8 / 8, moments.Skewness, 13);
        Assert.Equal((356.0 / 8 / 16) - 3, moments.ExcessKurtosis, 13);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(300)]
    [InlineData(1000)]
    public void With_TwoHalvesIsTheWhole(int cut)
    {
        var random = new Random(2);
        double[] values = [.. Enumerable.Range(0, 1000).Select(_ => -Math.Log(1 - random.NextDouble()))];
        var (whole, halves) = (Of(values), Of(values[..cut]).With(Of(values[cut..])));

        Assert.Equal(whole.Count, halves.Count);
        Assert.Equal(whole.Mean, halves.Mean, 12);
        Assert.Equal(whole.Variance, halves.Variance, 12);
        Assert.Equal(whole.Skewness, halves.Skewness, 11);
        Assert.Equal(whole.ExcessKurtosis, halves.ExcessKurtosis, 11);
    }

    // The sums of squares of numbers like these agree in all the digits a double has.
    [Fact]
    public void With_KeepsTheSpreadOfNumbersFarFromZero() => Assert.Equal(2.0 / 3, Of([1e9 + 1, 1e9 + 2, 1e9 + 3]).Variance, 9);

    [Fact]
    public void SampleVariance_OfTooFewIsNoNumber()
    {
        Assert.Equal(double.NaN, default(RunningMoments).SampleVariance);
        Assert.Equal(double.NaN, Of([3]).SampleVariance);
        Assert.Equal(0, Of([3]).Variance);
        Assert.Equal(double.NaN, Of([3, 3]).Skewness);
    }

    private static RunningMoments Of(IEnumerable<double> values) => values.Aggregate(default(RunningMoments), (moments, value) => moments.With(value));
}
