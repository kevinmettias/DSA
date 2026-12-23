namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite econometric estimation and autoregressive steady-state relations.</summary>
public static class RegressionEstimators
{
    /// <summary>Ordinary least-squares slope and intercept for paired observations.</summary>
    /// <param name="x">The regressor values.</param>
    /// <param name="y">The response values.</param>
    /// <returns>The fitted slope and intercept.</returns>
    public static (double Slope, double Intercept) Ols(IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        if (x.Count != y.Count || x.Count < 2)
        {
            throw new ArgumentException("At least two paired observations are required.");
        }

        var meanX = x.Average();
        var meanY = y.Average();
        var covariance = 0.0;
        var variance = 0.0;
        for (var index = 0; index < x.Count; index++)
        {
            var dx = x[index] - meanX;
            covariance += dx * (y[index] - meanY);
            variance += dx * dx;
        }

        if (variance <= 0)
        {
            throw new ArgumentException("The regressor must not be constant.", nameof(x));
        }

        var slope = covariance / variance;
        return (slope, meanY - (slope * meanX));
    }

    /// <summary>The steady state y* = c/(1 − ρ) of y_t = c + ρ y_{t−1}.</summary>
    /// <param name="intercept">The intercept c.</param>
    /// <param name="persistence">The persistence ρ with |ρ| &lt; 1.</param>
    /// <returns>The stationary mean.</returns>
    public static double AutoregressiveSteadyState(double intercept, double persistence)
    {
        if (Math.Abs(persistence) >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(persistence));
        }

        return intercept / (1 - persistence);
    }

    /// <summary>The log-log demand elasticity Δln Q / Δln P.</summary>
    /// <param name="quantityBefore">The base quantity, positive.</param>
    /// <param name="quantityAfter">The new quantity, positive.</param>
    /// <param name="priceBefore">The base price, positive.</param>
    /// <param name="priceAfter">The new price, positive.</param>
    /// <returns>The elasticity.</returns>
    public static double Elasticity(
        double quantityBefore, double quantityAfter, double priceBefore, double priceAfter)
    {
        if (quantityBefore <= 0 || quantityAfter <= 0 || priceBefore <= 0 || priceAfter <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantityBefore));
        }

        return Math.Log(quantityAfter / quantityBefore) / Math.Log(priceAfter / priceBefore);
    }
}
