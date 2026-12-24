using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>How the mean of independent trials approaches its expectation and the normal law, exactly and by simulation.</summary>
public static class LimitTheorems
{
    private const double CountTolerance = 1e-9;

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

    /// <summary>
    /// The chance that a sample mean misses its expectation by at least a margin. The law of large numbers says that it
    /// goes to zero as the sample grows.
    /// </summary>
    /// <param name="probability">The success probability, strictly between zero and one.</param>
    /// <param name="samples">The number of trials.</param>
    /// <param name="margin">The positive margin.</param>
    /// <returns>The exact binomial probability P(|X/n − p| ≥ margin).</returns>
    public static double DeviationProbability(double probability, int samples, double margin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(margin);
        return BinomialProbabilities(probability, samples)
            .Where((_, successes) => Math.Abs(successes - (samples * probability)) >= (samples * margin) - CountTolerance)
            .Sum();
    }

    /// <summary>
    /// The greatest gap between the distribution of the standardized number of successes and the standard normal law.
    /// The central limit theorem says that it goes to zero as the number of trials grows.
    /// </summary>
    /// <param name="probability">The success probability, strictly between zero and one.</param>
    /// <param name="samples">The number of trials.</param>
    /// <returns>The supremum of |P(Z ≤ x) − Φ(x)|.</returns>
    public static double DistanceToNormal(double probability, int samples)
    {
        var scale = Math.Sqrt(samples * probability * (1.0 - probability));
        var (greatest, below) = (0.0, 0.0);
        var successes = 0;

        // The distribution only jumps at whole counts, so the supremum is on one side of a jump.
        foreach (var mass in BinomialProbabilities(probability, samples))
        {
            var normal = BlackScholes.NormalCdf((successes - (samples * probability)) / scale);
            greatest = Math.Max(greatest, Math.Max(Math.Abs(below - normal), Math.Abs(below + mass - normal)));
            below += mass;
            successes++;
        }

        return greatest;
    }

    // Logarithms keep the first terms from underflowing when there are many trials.
    private static double[] BinomialProbabilities(double probability, int samples)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);

        if (!(probability is > 0.0 and < 1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        var masses = new double[samples + 1];
        var logarithm = samples * Math.Log(1.0 - probability);
        var logarithmOfOdds = Math.Log(probability) - Math.Log(1.0 - probability);

        for (var successes = 0; successes <= samples; successes++)
        {
            masses[successes] = Math.Exp(logarithm);
            logarithm += Math.Log(samples - successes) - Math.Log(successes + 1) + logarithmOfOdds;
        }

        return masses;
    }
}
