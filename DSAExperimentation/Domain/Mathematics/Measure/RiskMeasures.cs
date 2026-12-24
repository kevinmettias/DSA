namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Tail risk measures of an equally weighted sample of returns.</summary>
public static class RiskMeasures
{
    /// <summary>
    /// Value at risk as a return: the negative of the smallest loss that is exceeded with probability at
    /// most 1 − confidence.
    /// </summary>
    /// <param name="returns">The observed returns.</param>
    /// <param name="confidence">The confidence level in (0, 1), such as 0.95.</param>
    /// <returns>The return with the largest whole number of worse returns that the tail allows.</returns>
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
        return sorted[Math.Min(WholeObservationsInTail(confidence, sorted.Length), sorted.Length - 1)];
    }

    /// <summary>
    /// The average of returns at or below the VaR threshold: the tail conditional expectation. It counts the
    /// threshold observation in full, where expected shortfall counts only the part inside the tail.
    /// </summary>
    /// <param name="returns">The observed returns.</param>
    /// <param name="confidence">The confidence level in (0, 1).</param>
    /// <returns>The mean of the returns no better than the threshold.</returns>
    public static double ConditionalValueAtRisk(IReadOnlyList<double> returns, double confidence)
    {
        var threshold = ValueAtRisk(returns, confidence);
        var tail = returns.Where(value => value <= threshold).ToArray();
        return tail.Average();
    }

    // Rounding the confidence, its complement and the product moves the count by a few parts in 10^16 per
    // observation, enough to drop a whole count such as (1 - 0.9) * 10 just below its integer.
    private static int WholeObservationsInTail(double confidence, int count)
    {
        var tail = (1.0 - confidence) * count;
        var nearest = Math.Round(tail);
        return (int)(Math.Abs(tail - nearest) <= 1e-15 * count ? nearest : Math.Floor(tail));
    }
}
