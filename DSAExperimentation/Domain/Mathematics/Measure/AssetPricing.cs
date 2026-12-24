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

    /// <summary>Whether no portfolio of the stock and the bond can win without a chance of losing.</summary>
    /// <remarks>
    /// One share bought with borrowed money gains spot·(u − (1 + r)) or spot·(d − (1 + r)). Arbitrage is
    /// absent when those gains have opposite signs, which puts the risk-neutral probability strictly
    /// between 0 and 1, or when both are zero, where the stock is the bond.
    /// </remarks>
    /// <param name="spot">The current price, positive.</param>
    /// <param name="upFactor">The up multiplier.</param>
    /// <param name="downFactor">The down multiplier.</param>
    /// <param name="riskFreeRate">The risk-free rate.</param>
    /// <param name="tolerance">The gain per unit of price that counts as zero.</param>
    /// <returns>True when no arbitrage exists in the one-step model.</returns>
    public static bool IsArbitrageFree(
        double spot, double upFactor, double downFactor, double riskFreeRate, double tolerance = 1e-12)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spot);
        var upGain = spot * (upFactor - (1.0 + riskFreeRate));
        var downGain = spot * (downFactor - (1.0 + riskFreeRate));
        var isUpZero = Math.Abs(upGain) <= tolerance * spot;
        var isDownZero = Math.Abs(downGain) <= tolerance * spot;

        return isUpZero || isDownZero ? isUpZero && isDownZero : upGain > 0 != downGain > 0;
    }
}
