using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>How far a figure read off a sample can be trusted.</summary>
/// <param name="StandardError">How much the figure varies from sample to sample.</param>
/// <param name="Low">The lower end of the interval.</param>
/// <param name="High">The upper end.</param>
public readonly record struct ResamplingInterval(double StandardError, double Low, double High);

// Efron (1979). How a figure varies from one sample to the next could be seen by drawing more samples, and there
// are none; but the sample is the best picture there is of what it came from, so new samples are drawn from it, each as
// large and with repeats. That needs no formula for the figure's spread, which for a median, say, there is not. It
// cannot show what the sample missed: for a largest value, or a handful of samples, the interval is too narrow.
/// <summary>The spread of any figure read off a sample, by drawing from the sample again.</summary>
public static class Bootstrap
{
    private const int UsualResamples = 2000;
    private const double UsualCoverage = 0.95;

    /// <summary>Finds an interval for a figure.</summary>
    /// <param name="samples">The samples, two or more, independent of one another.</param>
    /// <param name="figure">Reads the figure off samples; it must not keep or change them.</param>
    /// <param name="coverage">How often the interval is to hold the true figure.</param>
    /// <param name="resamples">How many times to draw.</param>
    /// <param name="seed">Which draws.</param>
    /// <returns>The spread, and the interval that holds the middle share of the figures of all draws.</returns>
    public static ResamplingInterval Interval(
        IReadOnlyList<double> samples, Func<double[], double> figure, double coverage = UsualCoverage, int resamples = UsualResamples, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(figure);
        ArgumentOutOfRangeException.ThrowIfLessThan(samples.Count, 2, nameof(samples));
        ArgumentOutOfRangeException.ThrowIfLessThan(resamples, 2);

        if (!(coverage > 0 && coverage < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(coverage), "The coverage lies between 0 and 1.");
        }

        var random = new Pcg32(seed);
        var drawn = new double[samples.Count];
        var figures = new double[resamples];

        for (var index = 0; index < resamples; index++)
        {
            for (var slot = 0; slot < drawn.Length; slot++)
            {
                drawn[slot] = samples[(int)(random.NextFraction() * samples.Count)];
            }

            figures[index] = figure(drawn);
        }

        Array.Sort(figures);
        var spread = figures.Aggregate(default(RunningMoments), (moments, value) => moments.With(value));
        var outside = (1 - coverage) / 2;

        return new(Math.Sqrt(spread.SampleVariance), SampleQuantile.OfOrdered(figures, outside), SampleQuantile.OfOrdered(figures, 1 - outside));
    }
}
