namespace DSAExperimentation.Relations.Spaces.Clusters;

/// <summary>The parameters of a fitted one-dimensional Gaussian mixture.</summary>
/// <param name="Weights">The mixture weights.</param>
/// <param name="Means">The component means.</param>
/// <param name="Variances">The component variances.</param>
public sealed record GaussianMixture(double[] Weights, double[] Means, double[] Variances);

/// <summary>Expectation-maximization for a one-dimensional Gaussian mixture.</summary>
public static class GaussianMixture1D
{
    private const double VarianceFloor = 1e-9;

    /// <summary>Fits a Gaussian mixture by EM iterations.</summary>
    /// <param name="data">The one-dimensional observations.</param>
    /// <param name="componentCount">The number of components.</param>
    /// <param name="maxIterations">The maximum iteration count.</param>
    /// <returns>The fitted mixture parameters.</returns>
    public static GaussianMixture Fit(double[] data, int componentCount, int maxIterations = 100)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(componentCount);
        if (data.Length < componentCount)
        {
            throw new ArgumentException("Need at least as many observations as components.", nameof(data));
        }

        var sorted = data.Order().ToArray();
        var weights = Enumerable.Repeat(1.0 / componentCount, componentCount).ToArray();
        var means = new double[componentCount];
        var variances = new double[componentCount];
        var globalVariance = data.Sum(value => (value - data.Average()) * (value - data.Average())) / data.Length;

        for (var component = 0; component < componentCount; component++)
        {
            means[component] = sorted[(int)((component + 0.5) * data.Length / componentCount) % data.Length];
            variances[component] = Math.Max(globalVariance, VarianceFloor);
        }

        var responsibilities = new double[data.Length][];

        for (var iteration = 0; iteration < maxIterations; iteration++)
        {
            for (var index = 0; index < data.Length; index++)
            {
                responsibilities[index] = new double[componentCount];
                var total = 0.0;

                for (var component = 0; component < componentCount; component++)
                {
                    var value = weights[component] * Gaussian(data[index], means[component], variances[component]);
                    responsibilities[index][component] = value;
                    total += value;
                }

                if (total <= 0.0)
                {
                    responsibilities[index][0] = 1.0;
                }
                else
                {
                    for (var component = 0; component < componentCount; component++)
                    {
                        responsibilities[index][component] /= total;
                    }
                }
            }

            for (var component = 0; component < componentCount; component++)
            {
                var mass = 0.0;
                var mean = 0.0;

                for (var index = 0; index < data.Length; index++)
                {
                    mass += responsibilities[index][component];
                    mean += responsibilities[index][component] * data[index];
                }

                if (mass <= 1e-12)
                {
                    continue;
                }

                mean /= mass;
                var variance = 0.0;
                for (var index = 0; index < data.Length; index++)
                {
                    var difference = data[index] - mean;
                    variance += responsibilities[index][component] * difference * difference;
                }

                weights[component] = mass / data.Length;
                means[component] = mean;
                variances[component] = Math.Max(variance / mass, VarianceFloor);
            }
        }

        return new GaussianMixture(weights, means, variances);
    }

    private static double Gaussian(double value, double mean, double variance)
    {
        var difference = value - mean;
        return Math.Exp(-(difference * difference) / (2.0 * variance))
            / Math.Sqrt(2.0 * Math.PI * variance);
    }
}
