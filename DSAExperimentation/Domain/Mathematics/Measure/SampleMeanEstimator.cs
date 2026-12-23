using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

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
    /// <returns>The sample mean and standard error of the mean.</returns>
    public static (double Mean, double StandardError) Estimate(
        Sampler draw, int samples, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(draw);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        var generator = new Pcg32(seed);
        var sum = 0.0;
        var sumSquares = 0.0;
        for (var index = 0; index < samples; index++)
        {
            var value = draw(ref generator);
            sum += value;
            sumSquares += value * value;
        }

        var mean = sum / samples;
        if (samples == 1)
        {
            return (mean, 0);
        }

        var variance = Math.Max(0, (sumSquares - (samples * mean * mean)) / (samples - 1));
        return (mean, Math.Sqrt(variance / samples));
    }
}
