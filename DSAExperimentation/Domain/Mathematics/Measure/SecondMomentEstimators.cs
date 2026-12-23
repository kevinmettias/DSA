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

    /// <summary>Solves least squares with an intercept by normal equations.</summary>
    /// <param name="features">Feature rows, each with at least one predictor.</param>
    /// <param name="responses">The response values.</param>
    /// <returns>Coefficients [intercept, β₁, ...].</returns>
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
        var width = predictors + 1;
        if (features.Any(row => row.Length != predictors))
        {
            throw new ArgumentException("Feature rows must have equal length.", nameof(features));
        }

        var normal = new double[width, width];
        var rhs = new double[width];
        for (var sample = 0; sample < features.Count; sample++)
        {
            var row = new double[width];
            row[0] = 1;
            Array.Copy(features[sample], 0, row, 1, predictors);
            for (var first = 0; first < width; first++)
            {
                rhs[first] += row[first] * responses[sample];
                for (var second = 0; second < width; second++)
                {
                    normal[first, second] += row[first] * row[second];
                }
            }
        }

        return Solve(normal, rhs);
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
        if (Math.Abs(b) < 1e-12)
        {
            return a >= d ? [1, 0] : [0, 1];
        }

        var angle = 0.5 * Math.Atan2(2 * b, a - d);
        return [Math.Cos(angle), Math.Sin(angle)];
    }

    private static double[] Solve(double[,] matrix, double[] rhs)
    {
        var size = rhs.Length;
        var augmented = new double[size, size + 1];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                augmented[row, column] = matrix[row, column];
            }

            augmented[row, size] = rhs[row];
        }

        for (var column = 0; column < size; column++)
        {
            var pivot = column;
            for (var row = column + 1; row < size; row++)
            {
                if (Math.Abs(augmented[row, column]) > Math.Abs(augmented[pivot, column]))
                {
                    pivot = row;
                }
            }

            if (Math.Abs(augmented[pivot, column]) < 1e-12)
            {
                throw new InvalidOperationException("Normal equations are singular.");
            }

            if (pivot != column)
            {
                for (var inner = 0; inner <= size; inner++)
                {
                    (augmented[column, inner], augmented[pivot, inner]) = (augmented[pivot, inner], augmented[column, inner]);
                }
            }

            var scale = augmented[column, column];
            for (var inner = column; inner <= size; inner++)
            {
                augmented[column, inner] /= scale;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = augmented[row, column];
                for (var inner = column; inner <= size; inner++)
                {
                    augmented[row, inner] -= factor * augmented[column, inner];
                }
            }
        }

        var result = new double[size];
        for (var index = 0; index < size; index++)
        {
            result[index] = augmented[index, size];
        }

        return result;
    }
}
