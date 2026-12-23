namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite Rao-Blackwell variance reduction and Lehmann-Scheffe conditional averages.</summary>
public static class RaoBlackwell
{
    /// <summary>Computes original and conditioned estimator variances for Bernoulli samples.</summary>
    /// <param name="observations">The number of Bernoulli observations, at least one.</param>
    /// <param name="probability">The success probability in [0, 1].</param>
    /// <param name="estimator">The estimator as a function of the 0/1 sample vector.</param>
    /// <returns>The original and sufficient-statistic-conditioned variances.</returns>
    public static (double OriginalVariance, double ConditionedVariance) Variances(
        int observations, double probability, Func<int[], double> estimator)
    {
        ArgumentNullException.ThrowIfNull(estimator);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(observations);
        if (probability < 0 || probability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        var count = 1 << observations;
        var weights = new double[count];
        var values = new double[count];
        var sums = new int[count];
        for (var mask = 0; mask < count; mask++)
        {
            var sample = new int[observations];
            var successes = 0;
            for (var index = 0; index < observations; index++)
            {
                sample[index] = (mask >> index) & 1;
                successes += sample[index];
            }

            sums[mask] = successes;
            weights[mask] = Math.Pow(probability, successes) * Math.Pow(1 - probability, observations - successes);
            values[mask] = estimator(sample);
        }

        var originalMean = weights.Zip(values, (weight, value) => weight * value).Sum();
        var originalVariance = weights
            .Zip(values, (weight, value) => weight * Math.Pow(value - originalMean, 2))
            .Sum();

        var conditional = new Dictionary<int, (double WeightedSum, double Weight)>();
        for (var mask = 0; mask < count; mask++)
        {
            conditional.TryGetValue(sums[mask], out var current);
            conditional[sums[mask]] = (
                current.WeightedSum + (weights[mask] * values[mask]),
                current.Weight + weights[mask]);
        }

        var conditionedValues = new double[count];
        for (var mask = 0; mask < count; mask++)
        {
            var bucket = conditional[sums[mask]];
            conditionedValues[mask] = bucket.Weight <= 0 ? 0 : bucket.WeightedSum / bucket.Weight;
        }

        var conditionedMean = weights.Zip(conditionedValues, (weight, value) => weight * value).Sum();
        var conditionedVariance = weights
            .Zip(conditionedValues, (weight, value) => weight * Math.Pow(value - conditionedMean, 2))
            .Sum();
        return (originalVariance, conditionedVariance);
    }

    /// <summary>Returns the Lehmann-Scheffe conditional expectation for each sufficient-statistic value.</summary>
    /// <param name="observations">The number of observations.</param>
    /// <param name="probability">The success probability.</param>
    /// <param name="estimator">The estimator.</param>
    /// <returns>Unique conditional expectations indexed by the success count.</returns>
    public static double[] ConditionalExpectations(
        int observations, double probability, Func<int[], double> estimator)
    {
        ArgumentNullException.ThrowIfNull(estimator);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(observations);
        if (probability < 0 || probability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        var count = 1 << observations;
        var weighted = new double[observations + 1];
        var weights = new double[observations + 1];
        for (var mask = 0; mask < count; mask++)
        {
            var sample = new int[observations];
            var successes = 0;
            for (var index = 0; index < observations; index++)
            {
                sample[index] = (mask >> index) & 1;
                successes += sample[index];
            }

            var weight = Math.Pow(probability, successes)
                * Math.Pow(1 - probability, observations - successes);
            weighted[successes] += weight * estimator(sample);
            weights[successes] += weight;
        }

        var result = new double[observations + 1];
        for (var successes = 0; successes <= observations; successes++)
        {
            result[successes] = weights[successes] <= 0 ? 0 : weighted[successes] / weights[successes];
        }

        return result;
    }
}
