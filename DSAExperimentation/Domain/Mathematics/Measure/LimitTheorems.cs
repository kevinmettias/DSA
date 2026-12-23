using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The law of large numbers and central limit theorem as convergence facts.</summary>
public static class LimitTheorems
{
    /// <summary>The standard error of a Bernoulli sample mean: sqrt(p(1−p)/n).</summary>
    /// <param name="probability">The success probability in [0, 1].</param>
    /// <param name="samples">The sample count.</param>
    /// <returns>The standard error.</returns>
    public static double BernoulliStandardError(double probability, int samples)
    {
        if (probability < 0.0 || probability > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        return Math.Sqrt(probability * (1.0 - probability) / samples);
    }

    /// <summary>Simulates an empirical Bernoulli mean with a deterministic PRNG.</summary>
    /// <param name="probability">The success probability in [0, 1].</param>
    /// <param name="samples">The sample count.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The observed success fraction.</returns>
    public static double SimulateBernoulliMean(double probability, int samples, ulong seed = 1)
    {
        if (probability < 0.0 || probability > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        var generator = new Pcg32(seed);
        var successes = 0;

        for (var index = 0; index < samples; index++)
        {
            if (generator.NextUInt32() / (double)uint.MaxValue < probability)
            {
                successes++;
            }
        }

        return successes / (double)samples;
    }

    /// <summary>Simulates the standardized sum of Bernoulli trials for a deterministic CLT witness.</summary>
    /// <param name="trials">The per-sum trial count.</param>
    /// <param name="probability">The success probability in (0, 1).</param>
    /// <param name="repetitions">The number of simulated sums.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The mean and variance of the standardized sums.</returns>
    public static (double Mean, double Variance) SimulateStandardizedBinomial(
        int trials, double probability, int repetitions, ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trials);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(repetitions);
        if (probability <= 0.0 || probability >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        var generator = new Pcg32(seed);
        var scale = Math.Sqrt(trials * probability * (1.0 - probability));
        var mean = 0.0;
        var square = 0.0;

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            var successes = 0;
            for (var trial = 0; trial < trials; trial++)
            {
                if (generator.NextUInt32() / (double)uint.MaxValue < probability)
                {
                    successes++;
                }
            }

            var standardized = ((successes - (trials * probability)) / scale);
            mean += standardized;
            square += standardized * standardized;
        }

        mean /= repetitions;
        return (mean, (square / repetitions) - (mean * mean));
    }

    /// <summary>The law of large numbers: the sample mean converges in probability to the expectation.</summary>
    public const string LawOfLargeNumbers = "The sample mean converges in probability to the expectation.";

    /// <summary>The central limit theorem: the normalized sum converges to the standard normal law.</summary>
    public const string CentralLimitTheorem = "The normalized sum converges in distribution to N(0, 1).";
}
