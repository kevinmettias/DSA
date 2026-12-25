using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Domain.Science.Economics;

/// <summary>The choice between a high mean and a low variance for a mixture of risky assets, none of them sold short.</summary>
public static class MeanVariancePortfolio
{
    /// <summary>The weights that minimize half the variance less the risk tolerance times the mean.</summary>
    /// <param name="means">The mean return of each asset.</param>
    /// <param name="covariance">The covariance matrix of the returns.</param>
    /// <param name="riskTolerance">Half the variance that one unit of mean is worth; 0 gives the least variance of all.</param>
    /// <returns>Weights that are not negative and add up to 1.</returns>
    public static double[] Choose(double[] means, double[][] covariance, double riskTolerance)
    {
        ArgumentNullException.ThrowIfNull(means);
        ArgumentOutOfRangeException.ThrowIfNegative(riskTolerance);
        var size = means.Length;
        var start = new double[size];
        if (size > 0)
        {
            start[0] = 1.0;
        }

        return PairwiseQuadraticMinimizer.Minimize(
            covariance,
            [.. means.Select(mean => -riskTolerance * mean)],
            [.. Enumerable.Repeat(1.0, size)],
            [.. Enumerable.Repeat(1.0, size)],
            start);
    }

    /// <summary>The mean return of a mixture.</summary>
    /// <param name="means">The mean return of each asset.</param>
    /// <param name="weights">The weight of each asset.</param>
    /// <returns>The mean of the mixture.</returns>
    public static double Mean(double[] means, double[] weights) => means.Zip(weights, (mean, weight) => mean * weight).Sum();

    /// <summary>The variance of the return of a mixture.</summary>
    /// <param name="covariance">The covariance matrix of the returns.</param>
    /// <param name="weights">The weight of each asset.</param>
    /// <returns>The variance of the mixture.</returns>
    public static double Variance(double[][] covariance, double[] weights)
    {
        ArgumentNullException.ThrowIfNull(covariance);

        return covariance.Zip(weights, (row, weight) => weight * Mean(row, weights)).Sum();
    }
}
