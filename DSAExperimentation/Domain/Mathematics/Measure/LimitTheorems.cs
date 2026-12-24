using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>How the mean of independent trials approaches its expectation and the normal law, exactly and by simulation.</summary>
public static class LimitTheorems
{
    private const double CountTolerance = 1e-9;

    // Shevtsova, 2011: the smallest factor proved so far for which the bound holds for every law.
    private const double BerryEsseenFactor = 0.4748;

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
            if (generator.NextFraction() < probability)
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
                if (generator.NextFraction() < probability)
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
        return Outside(BinomialProbabilities(probability, samples), samples * probability, samples * margin);
    }

    /// <summary>The chance that the mean of independent draws misses its expectation by at least a margin.</summary>
    /// <param name="law">The chances of the values 0, 1, 2, … of one draw.</param>
    /// <param name="samples">The number of draws.</param>
    /// <param name="margin">The positive margin.</param>
    /// <returns>The exact chance.</returns>
    public static double DeviationProbability(IReadOnlyList<double> law, int samples, double margin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(margin);
        return Outside(SumProbabilities(law, samples), samples * MomentsOf(law).Mean, samples * margin);
    }

    // The variance of the mean of n draws is σ²/n, and a miss by the margin adds at least its square to it. The bound goes to zero
    // for every law, which is the law of large numbers.
    /// <summary>Chebyshev's bound on the chance that the mean of independent draws misses its expectation by a margin.</summary>
    /// <param name="law">The chances of the values 0, 1, 2, … of one draw.</param>
    /// <param name="samples">The number of draws.</param>
    /// <param name="margin">The positive margin.</param>
    /// <returns>The variance of the mean over the square of the margin.</returns>
    public static double ChebyshevBound(IReadOnlyList<double> law, int samples, double margin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(margin);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        return MomentsOf(law).Variance / (samples * margin * margin);
    }

    /// <summary>
    /// The greatest gap between the distribution of the standardized number of successes and the standard normal law.
    /// The central limit theorem says that it goes to zero as the number of trials grows.
    /// </summary>
    /// <param name="probability">The success probability, strictly between zero and one.</param>
    /// <param name="samples">The number of trials.</param>
    /// <returns>The supremum of |P(Z ≤ x) − Φ(x)|.</returns>
    public static double DistanceToNormal(double probability, int samples) => DistanceToNormal(
        BinomialProbabilities(probability, samples), samples * probability, samples * probability * (1.0 - probability));

    /// <summary>The greatest gap between the distribution of a standardized sum of independent draws and the standard normal law.</summary>
    /// <param name="law">The chances of the values 0, 1, 2, … of one draw, more than one of them above zero.</param>
    /// <param name="samples">The number of draws.</param>
    /// <returns>The supremum of |P(Z ≤ x) − Φ(x)|.</returns>
    public static double DistanceToNormal(IReadOnlyList<double> law, int samples)
    {
        var (mean, variance, _) = MomentsThatVary(law);
        return DistanceToNormal(SumProbabilities(law, samples), samples * mean, samples * variance);
    }

    // The bound goes to zero for every law, which is the central limit theorem, and says how fast.
    /// <summary>The bound of Berry and Esseen on the gap between a standardized sum of independent draws and the normal law.</summary>
    /// <param name="law">The chances of the values 0, 1, 2, … of one draw, more than one of them above zero.</param>
    /// <param name="samples">The number of draws.</param>
    /// <returns>0.4748·ρ/(σ³√n), where ρ is the mean of |X − E X|³.</returns>
    public static double BerryEsseenBound(IReadOnlyList<double> law, int samples)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        var (_, variance, third) = MomentsThatVary(law);
        return BerryEsseenFactor * third / (variance * Math.Sqrt(variance * samples));
    }

    private static double DistanceToNormal(double[] masses, double mean, double variance)
    {
        var (greatest, below) = (0.0, 0.0);

        // The distribution only jumps at whole numbers, so the supremum is on one side of a jump.
        for (var value = 0; value < masses.Length; value++)
        {
            var normal = BlackScholes.NormalCdf((value - mean) / Math.Sqrt(variance));
            greatest = Math.Max(greatest, Math.Max(Math.Abs(below - normal), Math.Abs(below + masses[value] - normal)));
            below += masses[value];
        }

        return greatest;
    }

    private static double Outside(double[] masses, double mean, double margin) =>
        masses.Where((_, value) => Math.Abs(value - mean) >= margin - CountTolerance).Sum();

    private static (double Mean, double Variance, double Third) MomentsThatVary(IReadOnlyList<double> law)
    {
        var moments = MomentsOf(law);

        return moments.Variance > 0 ? moments : throw new ArgumentException("A draw that is always the same has no normal limit.", nameof(law));
    }

    private static (double Mean, double Variance, double Third) MomentsOf(IReadOnlyList<double> law)
    {
        FiniteLaw.Require(law, nameof(law));
        var mean = law.Select((chance, value) => chance * value).Sum();
        double Moment(int power) => law.Select((chance, value) => chance * Math.Pow(Math.Abs(value - mean), power)).Sum();

        return (mean, Moment(2), Moment(3));
    }

    // The law of a sum of two independent numbers holds, for each value, the products of the chances that lead to it. Doubling the
    // number of draws takes few such steps. All terms are positive, so even the smallest chances keep their digits.
    private static double[] SumProbabilities(IReadOnlyList<double> law, int samples)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        double[] sum = [1.0];

        for (var bit = int.Log2(samples); bit >= 0; bit--)
        {
            sum = Added(sum, sum);

            if ((samples >> bit & 1) == 1)
            {
                sum = Added(sum, law);
            }
        }

        return sum;

        static double[] Added(double[] left, IReadOnlyList<double> right)
        {
            var added = new double[left.Length + right.Count - 1];

            for (var value = 0; value < left.Length; value++)
            {
                for (var other = 0; other < right.Count; other++)
                {
                    added[value + other] += left[value] * right[other];
                }
            }

            return added;
        }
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
