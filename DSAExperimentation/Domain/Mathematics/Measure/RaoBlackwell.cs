namespace DSAExperimentation.Domain.Mathematics.Measure;

// The number of successes is a sufficient statistic: once it is known, every arrangement of the successes among the
// observations is equally likely, whatever the success probability is. So the conditional expectation of an estimator is
// its plain average over the arrangements. The variance of the estimator is the average of its variances within those
// classes plus the variance of the class averages, and conditioning removes the first part.
/// <summary>Finite Rao-Blackwell variance reduction and Lehmann-Scheffe conditional averages.</summary>
public static class RaoBlackwell
{
    private const int LargestSample = 30;

    /// <summary>Computes original and conditioned estimator variances for Bernoulli samples.</summary>
    /// <param name="observations">The number of Bernoulli observations, from 1 to 30.</param>
    /// <param name="probability">The success probability in [0, 1].</param>
    /// <param name="estimator">The estimator as a function of the 0/1 sample vector.</param>
    /// <returns>The original and sufficient-statistic-conditioned variances.</returns>
    public static (double OriginalVariance, double ConditionedVariance) Variances(
        int observations, double probability, Func<int[], double> estimator)
    {
        var classes = ByNumberOfSuccesses(observations, probability, estimator);
        double[] chances =
        [
            .. classes.Select((samples, successes) =>
                samples.Count * Math.Pow(probability, successes) * Math.Pow(1 - probability, observations - successes)),
        ];
        var mean = classes.Zip(chances, (samples, chance) => chance * samples.Mean).Sum();
        var within = classes.Zip(chances, (samples, chance) => chance * samples.SquaredDeviations / samples.Count).Sum();
        var between = classes.Zip(chances, (samples, chance) => chance * Math.Pow(samples.Mean - mean, 2)).Sum();

        return (within + between, between);
    }

    /// <summary>Returns the Lehmann-Scheffe conditional expectation for each sufficient-statistic value.</summary>
    /// <param name="observations">The number of observations, from 1 to 30.</param>
    /// <param name="probability">The success probability, on which the result does not depend.</param>
    /// <param name="estimator">The estimator.</param>
    /// <returns>Unique conditional expectations indexed by the success count.</returns>
    public static double[] ConditionalExpectations(
        int observations, double probability, Func<int[], double> estimator) =>
        [.. ByNumberOfSuccesses(observations, probability, estimator).Select(samples => samples.Mean)];

    private static (long Count, double Mean, double SquaredDeviations)[] ByNumberOfSuccesses(
        int observations, double probability, Func<int[], double> estimator)
    {
        ArgumentNullException.ThrowIfNull(estimator);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(observations);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(observations, LargestSample);
        if (!(probability >= 0 && probability <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        var classes = new (long Count, double Mean, double SquaredDeviations)[observations + 1];

        for (var mask = 0; mask < 1 << observations; mask++)
        {
            var sample = new int[observations];
            for (var index = 0; index < observations; index++)
            {
                sample[index] = (mask >> index) & 1;
            }

            var value = estimator(sample);
            ref var samples = ref classes[System.Numerics.BitOperations.PopCount((uint)mask)];
            var deviation = value - samples.Mean;
            samples.Count++;
            samples.Mean += deviation / samples.Count;
            samples.SquaredDeviations += deviation * (value - samples.Mean);
        }

        return classes;
    }
}
