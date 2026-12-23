using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Concentration inequalities: Markov, Chebyshev and Hoeffding bounds.</summary>
public static class Concentration
{
    /// <summary>Markov's inequality P(X ≥ a) ≤ E[X]/a for nonnegative X.</summary>
    /// <param name="expectation">The nonnegative mean.</param>
    /// <param name="threshold">The positive threshold.</param>
    /// <returns>The upper bound.</returns>
    public static double Markov(double expectation, double threshold)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(expectation);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threshold);
        return Math.Min(1.0, expectation / threshold);
    }

    /// <summary>Chebyshev's inequality P(|X − μ| ≥ d) ≤ Var(X)/d².</summary>
    /// <param name="variance">The nonnegative variance.</param>
    /// <param name="deviation">The positive deviation.</param>
    /// <returns>The upper bound.</returns>
    public static double Chebyshev(double variance, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(variance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviation);
        return Math.Min(1.0, variance / (deviation * deviation));
    }

    /// <summary>The Chernoff upper tail exp(−n D(p + δ ‖ p)) for the empirical mean of Bernoulli(p).</summary>
    /// <param name="samples">The number of trials.</param>
    /// <param name="probability">The success probability in (0, 1).</param>
    /// <param name="deviation">The positive deviation in (0, 1 − p).</param>
    /// <returns>The upper-tail bound.</returns>
    public static double ChernoffBernoulli(int samples, double probability, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        if (probability <= 0.0 || probability >= 1.0 || deviation <= 0.0 || probability + deviation >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(deviation));
        }

        var shifted = probability + deviation;
        var divergence = (shifted * Math.Log(shifted / probability))
            + ((1.0 - shifted) * Math.Log((1.0 - shifted) / (1.0 - probability)));
        return Math.Min(1.0, Math.Exp(-samples * divergence));
    }

    /// <summary>Hoeffding's bound 2 exp(−2 n δ² / range²) for the sample mean of bounded variables.</summary>
    /// <param name="samples">The sample count.</param>
    /// <param name="rangeWidth">The range width b − a.</param>
    /// <param name="deviation">The positive deviation from the mean.</param>
    /// <returns>The two-sided tail upper bound.</returns>
    public static double Hoeffding(int samples, double rangeWidth, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rangeWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviation);
        return Math.Min(1.0, 2.0 * Math.Exp(-2.0 * samples * deviation * deviation / (rangeWidth * rangeWidth)));
    }
}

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

/// <summary>Bayes' rule for a binary hypothesis test.</summary>
public static class BayesRule
{
    /// <summary>The posterior probability of a hypothesis from a prior and a two-outcome likelihood.</summary>
    /// <param name="prior">The prior probability of the hypothesis in [0, 1].</param>
    /// <param name="sensitivity">P(positive | hypothesis).</param>
    /// <param name="falsePositive">P(positive | not hypothesis).</param>
    /// <returns>The posterior P(hypothesis | positive).</returns>
    public static double Posterior(double prior, double sensitivity, double falsePositive)
    {
        if (prior < 0.0 || prior > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(prior));
        }

        if (sensitivity < 0.0 || sensitivity > 1.0 || falsePositive < 0.0 || falsePositive > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(sensitivity), "Likelihoods must be probabilities.");
        }

        var numerator = prior * sensitivity;
        var denominator = numerator + ((1.0 - prior) * falsePositive);
        return denominator == 0.0 ? 0.0 : numerator / denominator;
    }
}
