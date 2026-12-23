namespace DSAExperimentation.Domain.Mathematics.Measure;

public static class RiskMeasures
{
    /// <summary>The lower quantile VaR at a confidence level.</summary>
    /// <param name="returns">The observed returns.</param>
    /// <param name="confidence">The confidence level in (0, 1), such as 0.95.</param>
    /// <returns>The quantile at (1 − confidence).</returns>
    public static double ValueAtRisk(IReadOnlyList<double> returns, double confidence)
    {
        ArgumentNullException.ThrowIfNull(returns);
        if (returns.Count == 0)
        {
            throw new ArgumentException("Returns must be nonempty.", nameof(returns));
        }

        if (confidence <= 0.0 || confidence >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(confidence));
        }

        var sorted = returns.Order().ToArray();
        var index = Math.Clamp((int)Math.Floor((1.0 - confidence) * sorted.Length), 0, sorted.Length - 1);
        return sorted[index];
    }

    /// <summary>The average of returns at or below the VaR threshold.</summary>
    /// <param name="returns">The observed returns.</param>
    /// <param name="confidence">The confidence level in (0, 1).</param>
    /// <returns>The expected shortfall (CVaR).</returns>
    public static double ConditionalValueAtRisk(IReadOnlyList<double> returns, double confidence)
    {
        var threshold = ValueAtRisk(returns, confidence);
        var tail = returns.Where(value => value <= threshold).ToArray();
        return tail.Average();
    }
}
