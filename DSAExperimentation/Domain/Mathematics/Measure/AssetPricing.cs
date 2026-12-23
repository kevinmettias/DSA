namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The fundamental theorem of asset pricing in the one-step binomial model.</summary>
public static class AssetPricing
{
    /// <summary>The unique risk-neutral probability (1 + r − d)/(u − d).</summary>
    /// <param name="upFactor">The up multiplier u.</param>
    /// <param name="downFactor">The down multiplier d.</param>
    /// <param name="riskFreeRate">The risk-free rate r.</param>
    /// <returns>The risk-neutral up probability.</returns>
    public static double RiskNeutralProbability(double upFactor, double downFactor, double riskFreeRate) =>
        (1.0 + riskFreeRate - downFactor) / (upFactor - downFactor);

    /// <summary>Whether the discounted price process is a martingale under the risk-neutral measure.</summary>
    /// <param name="spot">The current price.</param>
    /// <param name="upFactor">The up multiplier.</param>
    /// <param name="downFactor">The down multiplier.</param>
    /// <param name="riskFreeRate">The risk-free rate.</param>
    /// <param name="tolerance">The equality tolerance.</param>
    /// <returns>True when no arbitrage holds in the one-step model.</returns>
    public static bool IsArbitrageFree(
        double spot, double upFactor, double downFactor, double riskFreeRate, double tolerance = 1e-12)
    {
        var probability = RiskNeutralProbability(upFactor, downFactor, riskFreeRate);
        if (probability < 0.0 || probability > 1.0)
        {
            return false;
        }

        var expected = probability * spot * upFactor + (1.0 - probability) * spot * downFactor;
        return Math.Abs((expected / (1.0 + riskFreeRate)) - spot) <= tolerance;
    }
}
