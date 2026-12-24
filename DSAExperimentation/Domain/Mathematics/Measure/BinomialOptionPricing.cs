namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The risk-neutral binomial option-pricing model.</summary>
public static class BinomialOptionPricing
{
    /// <summary>Prices a European call by backward induction on the recombining tree.</summary>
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

        var probability = (1.0 + riskFreeRate - downFactor) / (upFactor - downFactor);
        if (probability <= 0.0 || probability >= 1.0)
        {
            throw new ArgumentException("The no-arbitrage condition fails for these parameters.");
        }

        var values = new double[steps + 1];
        for (var up = 0; up <= steps; up++)
        {
            var terminal = spot * Math.Pow(upFactor, up) * Math.Pow(downFactor, steps - up);
            values[up] = Math.Max(0.0, terminal - strike);
        }

        for (var step = steps - 1; step >= 0; step--)
        {
            for (var up = 0; up <= step; up++)
            {
                values[up] = (probability * values[up + 1] + (1.0 - probability) * values[up]) / (1.0 + riskFreeRate);
            }
        }

        return values[0];
    }
}
