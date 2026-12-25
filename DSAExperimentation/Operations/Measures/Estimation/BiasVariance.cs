namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>The bias-variance decomposition of a point's squared prediction error.</summary>
public static class BiasVariance
{
    /// <summary>Decomposes the mean squared prediction error at one point.</summary>
    /// <param name="predictions">One prediction per training sample.</param>
    /// <param name="target">The true value.</param>
    /// <returns>The squared bias, variance and total error.</returns>
    public static (double SquaredBias, double Variance, double Total) Decompose(
        IReadOnlyList<double> predictions, double target)
    {
        ArgumentNullException.ThrowIfNull(predictions);
        ArgumentOutOfRangeException.ThrowIfZero(predictions.Count);
        var mean = predictions.Average();
        var variance = predictions.Sum(value => (value - mean) * (value - mean)) / predictions.Count;
        var squaredBias = (mean - target) * (mean - target);
        var total = predictions.Sum(value => (value - target) * (value - target)) / predictions.Count;
        return (squaredBias, variance, total);
    }
}
