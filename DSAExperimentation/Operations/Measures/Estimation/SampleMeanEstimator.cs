using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>A sampler that advances the mutable deterministic PRNG.</summary>
/// <param name="generator">The generator state by reference.</param>
/// <returns>The sampled value.</returns>
public delegate double Sampler(ref Pcg32 generator);

/// <summary>Deterministic Monte Carlo mean and standard-error estimation driven by the repository PRNG.</summary>
public static class SampleMeanEstimator
{
    /// <summary>Estimates the mean and standard error of a sampler.</summary>
    /// <param name="draw">The sampler receiving the deterministic generator by reference.</param>
    /// <param name="samples">The number of independent draws, positive.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The sample mean and standard error of the mean, which is not a number for a single draw.</returns>
    public static (double Mean, double StandardError) Estimate(
        Sampler draw, int samples, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(draw);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        var generator = new Pcg32(seed);
        var mean = 0.0;
        var squaredDeviations = 0.0;

        // The deviations are from the running mean, so a mean that is large beside them takes no digits from them.
        for (var count = 1; count <= samples; count++)
        {
            var value = draw(ref generator);
            var deviation = value - mean;
            mean += deviation / count;
            squaredDeviations += deviation * (value - mean);
        }

        return (mean, samples == 1 ? double.NaN : Math.Sqrt(squaredDeviations / (samples - 1) / samples));
    }
}
