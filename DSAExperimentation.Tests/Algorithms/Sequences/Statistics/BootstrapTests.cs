using DSAExperimentation.Algorithms.Sequences.Statistics;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Statistics;

public sealed class BootstrapTests
{
    // For the mean there is a formula to compare with: the root of the variance over the number of samples.
    [Fact]
    public void Interval_OfTheMeanHasItsStandardError()
    {
        double[] samples = [.. Enumerable.Range(1, 50).Select(index => Math.Sqrt(index))];
        var variance = samples.Aggregate(default(RunningMoments), (moments, value) => moments.With(value)).Variance;
        var interval = Bootstrap.Interval(samples, drawn => drawn.Average(), resamples: 20_000);
        var error = Math.Sqrt(variance / samples.Length);

        Assert.Equal(1, interval.StandardError / error, 0.03);
        Assert.Equal(samples.Average() - (1.96 * error), interval.Low, 0.1 * error);
        Assert.Equal(samples.Average() + (1.96 * error), interval.High, 0.1 * error);
    }

    // What a coverage promises: of many samples, about that share have an interval that holds the true median, ln 2.
    [Fact]
    public void Interval_HoldsTheMedianAsOftenAsItPromises()
    {
        var random = new Random(6);
        var held = Enumerable.Range(0, 400).Count(trial =>
        {
            double[] samples = [.. Enumerable.Range(0, 60).Select(_ => -Math.Log(1 - random.NextDouble()))];
            var interval = Bootstrap.Interval(samples, drawn => SampleQuantile.Of(drawn, 0.5), coverage: 0.9, resamples: 300, seed: (ulong)trial);
            return interval.Low <= Math.Log(2) && Math.Log(2) <= interval.High;
        });

        Assert.InRange(held / 400.0, 0.85, 0.95);
    }

    [Fact]
    public void Interval_RefusesWhatItCannotDrawFrom()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Bootstrap.Interval([1], drawn => drawn[0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bootstrap.Interval([1, 2], drawn => drawn[0], coverage: 1));
    }
}
