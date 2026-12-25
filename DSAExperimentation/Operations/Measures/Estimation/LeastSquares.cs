namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Ordinary least squares as the orthogonal projection onto the regression column space.</summary>
public static class LeastSquares
{
    /// <summary>Fits the least-squares line y = slope·x + intercept.</summary>
    /// <param name="xs">The predictor values.</param>
    /// <param name="ys">The response values.</param>
    /// <returns>The fitted slope and intercept.</returns>
    public static (double Slope, double Intercept) FitLine(IReadOnlyList<double> xs, IReadOnlyList<double> ys)
    {
        ArgumentNullException.ThrowIfNull(xs);
        ArgumentNullException.ThrowIfNull(ys);
        if (xs.Count != ys.Count || xs.Count < 2)
        {
            throw new ArgumentException("Need at least two paired observations.");
        }

        // Tested on the predictors themselves: rounding of their mean gives equal ones a spread that is not zero.
        if (xs.All(x => x.Equals(xs[0])))
        {
            throw new ArgumentException("The predictors must not all be equal.", nameof(xs));
        }

        var count = xs.Count;
        var meanX = xs.Average();
        var meanY = ys.Average();
        var covariance = 0.0;
        var variance = 0.0;

        for (var index = 0; index < count; index++)
        {
            var dx = xs[index] - meanX;
            covariance += dx * (ys[index] - meanY);
            variance += dx * dx;
        }

        var slope = covariance / variance;
        return (slope, meanY - (slope * meanX));
    }
}
