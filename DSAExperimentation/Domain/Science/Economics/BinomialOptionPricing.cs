using DSAExperimentation.Transformations.RealFunctions.Interpolation;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Domain.Science.Economics;

// The price is the mean payoff under the one chance of a rise that makes the stock earn what the bond does, discounted.
// Stepping back through the tree takes the mean of two payoffs at a time, which is de Casteljau's recurrence.
/// <summary>The risk-neutral binomial option-pricing model.</summary>
public static class BinomialOptionPricing
{
    /// <summary>Prices a European call by stepping back through the recombining tree.</summary>
    /// <param name="spot">The current spot price.</param>
    /// <param name="strike">The strike price.</param>
    /// <param name="upFactor">The up multiplier u.</param>
    /// <param name="downFactor">The down multiplier d.</param>
    /// <param name="riskFreeRate">The per-step risk-free rate r.</param>
    /// <param name="steps">The number of steps.</param>
    /// <returns>The no-arbitrage call price.</returns>
    public static double CallValue(
        double spot, double strike, double upFactor, double downFactor, double riskFreeRate, int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        if (upFactor <= downFactor)
        {
            throw new ArgumentException("The up factor must exceed the down factor.");
        }

        var probability = AssetPricing.RiskNeutralProbability(upFactor, downFactor, riskFreeRate);
        if (probability is not (> 0.0 and < 1.0))
        {
            throw new ArgumentException("The no-arbitrage condition fails for these parameters.");
        }

        var payoffs = Enumerable.Range(0, steps + 1)
            .Select(rises => Math.Max(0.0, (spot * Math.Pow(upFactor, rises) * Math.Pow(downFactor, steps - rises)) - strike));

        return BernsteinPolynomial.Evaluate([.. payoffs], new UnitInterval(probability)) / Math.Pow(1.0 + riskFreeRate, steps);
    }
}
