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

/// <summary>Finite natural exponential family log-partition gradient and Legendre duality.</summary>
public static class ExponentialFamilies
{
    /// <summary>Bernoulli log-partition A(θ) = log(1 + e^θ).</summary>
    /// <param name="theta">The natural parameter θ.</param>
    /// <returns>The log-partition value.</returns>
    public static double BernoulliLogPartition(double theta) =>
        Math.Log(1 + Math.Exp(theta));

    /// <summary>The mean parameter μ(θ) = ∂A/∂θ = sigmoid(θ).</summary>
    /// <param name="theta">The natural parameter θ.</param>
    /// <returns>The mean μ.</returns>
    public static double BernoulliMean(double theta) =>
        1.0 / (1.0 + Math.Exp(-theta));

    /// <summary>The Legendre conjugate A*(μ) = μ log μ + (1−μ) log(1−μ).</summary>
    /// <param name="mean">The mean parameter μ in (0, 1).</param>
    /// <returns>The conjugate value.</returns>
    public static double LegendreConjugate(double mean)
    {
        if (mean <= 0 || mean >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        return (mean * Math.Log(mean)) + ((1 - mean) * Math.Log(1 - mean));
    }
}

/// <summary>Finite Gauss-Markov OLS residual orthogonality and projection witness.</summary>
public static class GaussMarkov
{
    /// <summary>Computes residuals of linear least squares with an intercept.</summary>
    /// <param name="features">Feature rows.</param>
    /// <param name="response">Response values.</param>
    /// <returns>The residuals r = y − Xβ.</returns>
    public static double[] Residuals(IReadOnlyList<double[]> features, IReadOnlyList<double> response)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(response);
        var coefficients = SecondMomentEstimators.OlsWithIntercept(features, response);
        var residuals = new double[response.Count];
        for (var sample = 0; sample < response.Count; sample++)
        {
            var prediction = coefficients[0];
            for (var column = 0; column < features[sample].Length; column++)
            {
                prediction += coefficients[column + 1] * features[sample][column];
            }

            residuals[sample] = response[sample] - prediction;
        }

        return residuals;
    }

    /// <summary>Checks that residuals are orthogonal to intercept and every design column.</summary>
    /// <param name="features">Feature rows.</param>
    /// <param name="response">Response values.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when Xᵀr = 0 including the intercept column.</returns>
    public static bool ResidualsOrthogonalToDesign(
        IReadOnlyList<double[]> features, IReadOnlyList<double> response, double tolerance = 1e-9)
    {
        var residuals = Residuals(features, response);
        if (Math.Abs(residuals.Sum()) > tolerance)
        {
            return false;
        }

        var width = features[0].Length;
        for (var column = 0; column < width; column++)
        {
            var dot = 0.0;
            for (var sample = 0; sample < residuals.Length; sample++)
            {
                dot += features[sample][column] * residuals[sample];
            }

            if (Math.Abs(dot) > tolerance)
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>Bernoulli large-deviation rate function as the Legendre transform of the log-MGF.</summary>
public static class LargeDeviations
{
    /// <summary>The Bernoulli log moment-generating function log(1 − p + p e^θ).</summary>
    /// <param name="theta">The tilting parameter θ.</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The cumulant generating function.</returns>
    public static double LogMomentGenerator(double theta, double probability)
    {
        if (probability <= 0 || probability >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        return Math.Log((1 - probability) + (probability * Math.Exp(theta)));
    }

    /// <summary>The Cramér rate function sup_θ (θ x − log M(θ)) evaluated numerically.</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The large-deviation rate.</returns>
    public static double LegendreRate(double mean, double probability)
    {
        if (mean <= 0 || mean >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        var best = double.NegativeInfinity;
        for (var step = -600; step <= 600; step++)
        {
            var theta = step / 20.0;
            var value = (theta * mean) - LogMomentGenerator(theta, probability);
            if (value > best)
            {
                best = value;
            }
        }

        return best;
    }

    /// <summary>The closed-form Bernoulli rate x log(x/p) + (1−x) log((1−x)/(1−p)).</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The rate value.</returns>
    public static double RateFunction(double mean, double probability)
    {
        if (mean <= 0 || mean >= 1 || probability <= 0 || probability >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        return (mean * Math.Log(mean / probability))
            + ((1 - mean) * Math.Log((1 - mean) / (1 - probability)));
    }
}
