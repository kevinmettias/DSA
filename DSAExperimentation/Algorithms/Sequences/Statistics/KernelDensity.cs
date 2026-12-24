namespace DSAExperimentation.Algorithms.Sequences.Statistics;

// A histogram without its boxes: every sample is spread out a little and the pieces are added up. The shape matters
// little and the width much: too narrow shows the samples, too wide hides what they have to say. The usual rule
// (Silverman, 1986) is right for one hump like the bell curve's and somewhat too wide for anything else; the lesser of two
// measures of spread keeps a few far samples from widening it.
/// <summary>The density that samples were drawn from, as they suggest it.</summary>
/// <typeparam name="TKernel">The shape into which each sample is spread.</typeparam>
public sealed class KernelDensity<TKernel>
    where TKernel : struct, IDensityKernel
{
    private const double QuartilesApart = 1.349;

    private readonly double[] _samples;

    /// <summary>How wide each sample is spread: the standard deviation of its shape.</summary>
    public double Width { get; }

    /// <summary>Spreads samples by a given width.</summary>
    /// <param name="samples">The samples.</param>
    /// <param name="width">The width.</param>
    /// <exception cref="ArgumentException">There are no samples.</exception>
    public KernelDensity(IReadOnlyList<double> samples, double width)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        (_samples, Width) = (samples.Count > 0 ? [.. samples] : throw new ArgumentException("There must be a sample.", nameof(samples)), width);
    }

    /// <summary>Spreads samples by the width of Silverman's rule.</summary>
    /// <param name="samples">The samples, not all the same.</param>
    /// <returns>The density.</returns>
    /// <exception cref="ArgumentException">The samples do not vary.</exception>
    public static KernelDensity<TKernel> Of(IReadOnlyList<double> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        double[] ordered = [.. samples.Order()];
        var deviation = Math.Sqrt(ordered.Aggregate(default(RunningMoments), (moments, value) => moments.With(value)).SampleVariance);

        if (!(deviation > 0))
        {
            throw new ArgumentException("The samples must vary.", nameof(samples));
        }

        var fromQuartiles = (SampleQuantile.OfOrdered(ordered, 0.75) - SampleQuantile.OfOrdered(ordered, 0.25)) / QuartilesApart;
        var spread = fromQuartiles > 0 ? Math.Min(deviation, fromQuartiles) : deviation;

        return new(ordered, 0.9 * spread * Math.Pow(ordered.Length, -0.2));
    }

    /// <summary>Reads the density.</summary>
    /// <param name="at">Where.</param>
    /// <returns>The density.</returns>
    public double Evaluate(double at) => _samples.Sum(sample => TKernel.Density((at - sample) / Width)) / (_samples.Length * Width);
}
