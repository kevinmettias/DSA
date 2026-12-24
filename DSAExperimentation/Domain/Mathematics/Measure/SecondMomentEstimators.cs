using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite multivariate covariance, OLS and 2D principal-component witnesses.</summary>
public static class SecondMomentEstimators
{
    /// <summary>The sample covariance matrix of paired dimensional observations.</summary>
    /// <param name="samples">One observation vector per row.</param>
    /// <returns>The covariance matrix.</returns>
    public static double[,] Covariance(IReadOnlyList<double[]> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (samples.Count < 2)
        {
            throw new ArgumentException("At least two observations are required.", nameof(samples));
        }

        var dimensions = samples[0].Length;
        if (dimensions == 0 || samples.Any(sample => sample.Length != dimensions))
        {
            throw new ArgumentException("Observations must be nonempty and equally sized.", nameof(samples));
        }

        var mean = new double[dimensions];
        foreach (var sample in samples)
        {
            for (var index = 0; index < dimensions; index++)
            {
                mean[index] += sample[index];
            }
        }

        for (var index = 0; index < dimensions; index++)
        {
            mean[index] /= samples.Count;
        }

        var covariance = new double[dimensions, dimensions];
        foreach (var sample in samples)
        {
            for (var row = 0; row < dimensions; row++)
            {
                for (var column = 0; column < dimensions; column++)
                {
                    covariance[row, column] += (sample[row] - mean[row]) * (sample[column] - mean[column]);
                }
            }
        }

        for (var row = 0; row < dimensions; row++)
        {
            for (var column = 0; column < dimensions; column++)
            {
                covariance[row, column] /= samples.Count - 1;
            }
        }

        return covariance;
    }

    // The means are taken off first. The fitted plane passes through them, which gives the intercept, and what is left
    // is the spread of each predictor, which its square would hide when the predictor is far from zero.
    /// <summary>Solves least squares with an intercept by normal equations.</summary>
    /// <param name="features">Feature rows, each with at least one predictor.</param>
    /// <param name="responses">The response values.</param>
    /// <returns>Coefficients [intercept, β₁, ...].</returns>
    /// <exception cref="InvalidOperationException">A predictor is constant or a combination of the others.</exception>
    public static double[] OlsWithIntercept(
        IReadOnlyList<double[]> features, IReadOnlyList<double> responses)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(responses);
        if (features.Count < 2 || features.Count != responses.Count || features[0].Length == 0)
        {
            throw new ArgumentException("Need paired nonempty observations.");
        }

        var predictors = features[0].Length;
        if (features.Any(row => row.Length != predictors))
        {
            throw new ArgumentException("Feature rows must have equal length.", nameof(features));
        }

        var columns = Enumerable.Range(0, predictors).ToArray();
        if (Array.Exists(columns, column => features.All(row => row[column].Equals(features[0][column]))))
        {
            throw new InvalidOperationException("A constant predictor cannot be told from the intercept.");
        }

        double[] means = [.. columns.Select(column => features.Average(row => row[column]))];
        double[] spreads = [.. columns.Select(column => features.Max(row => Math.Abs(row[column] - means[column])))];
        var meanResponse = responses.Average();
        var normal = new double[predictors, predictors];
        var rhs = new double[predictors];
        for (var sample = 0; sample < features.Count; sample++)
        {
            double[] row = [.. columns.Select(column => (features[sample][column] - means[column]) / spreads[column])];
            foreach (var first in columns)
            {
                rhs[first] += row[first] * (responses[sample] - meanResponse);
                foreach (var second in columns)
                {
                    normal[first, second] += row[first] * row[second];
                }
            }
        }

        var solution = LinearSystem.Solve(normal, rhs) ?? throw new InvalidOperationException("Normal equations are singular.");
        double[] slopes = [.. columns.Select(column => solution[column] / spreads[column])];

        return [meanResponse - EuclideanInnerProduct.InnerProduct(slopes, means), .. slopes];
    }

    /// <summary>The leading unit eigenvector of a 2x2 symmetric covariance matrix.</summary>
    /// <param name="covariance">The 2x2 symmetric covariance matrix.</param>
    /// <returns>The leading principal-component direction.</returns>
    public static double[] FirstPrincipalComponent(double[,] covariance)
    {
        if (covariance.GetLength(0) != 2 || covariance.GetLength(1) != 2)
        {
            throw new ArgumentException("Only 2x2 covariance matrices are supported.", nameof(covariance));
        }

        var a = covariance[0, 0];
        var b = covariance[0, 1];
        var d = covariance[1, 1];
        if (b == 0.0)
        {
            return a >= d ? [1, 0] : [0, 1];
        }

        var angle = 0.5 * Math.Atan2(2 * b, a - d);
        return [Math.Cos(angle), Math.Sin(angle)];
    }
}
