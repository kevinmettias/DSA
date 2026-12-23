namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Time value of money: discounting, compounding and annuities.</summary>
public static class TimeValue
{
    /// <summary>The present value of one future cash flow.</summary>
    /// <param name="futureValue">The future cash flow.</param>
    /// <param name="rate">The per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The discounted value.</returns>
    public static double PresentValue(double futureValue, double rate, int periods) =>
        futureValue / Math.Pow(1.0 + rate, periods);

    /// <summary>The future value of one present cash flow.</summary>
    /// <param name="presentValue">The present cash flow.</param>
    /// <param name="rate">The per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The compounded value.</returns>
    public static double FutureValue(double presentValue, double rate, int periods) =>
        presentValue * Math.Pow(1.0 + rate, periods);

    /// <summary>The present value of an ordinary annuity.</summary>
    /// <param name="payment">The per-period payment.</param>
    /// <param name="rate">The positive per-period rate.</param>
    /// <param name="periods">The number of periods.</param>
    /// <returns>The annuity present value.</returns>
    public static double AnnuityPresentValue(double payment, double rate, int periods)
    {
        if (rate <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(rate));
        }

        return payment * (1.0 - Math.Pow(1.0 + rate, -periods)) / rate;
    }
}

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
        if (probability < 0.0 || probability > 1.0)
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

/// <summary>Value-at-risk and conditional value-at-risk from finite returns.</summary>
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
