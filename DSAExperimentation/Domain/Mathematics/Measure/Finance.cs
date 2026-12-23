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
/// <summary>Closed-form Black-Scholes call/put pricing and put-call parity.</summary>
public static class BlackScholes
{
    /// <summary>The standard normal cumulative distribution function.</summary>
    /// <param name="value">The z-score.</param>
    /// <returns>Φ(value).</returns>
    public static double NormalCdf(double value)
    {
        const double p = 0.3275911;
        const double a1 = 0.254829592;
        const double a2 = -0.284496736;
        const double a3 = 1.421413741;
        const double a4 = -1.453152027;
        const double a5 = 1.061405429;
        var sign = value < 0 ? -1.0 : 1.0;
        var x = Math.Abs(value) / Math.Sqrt(2.0);
        var t = 1.0 / (1.0 + (p * x));
        var polynomial = (((((a5 * t) + a4) * t) + a3) * t + a2) * t + a1;
        var erf = 1.0 - (polynomial * t * Math.Exp(-x * x));
        return 0.5 * (1.0 + (sign * erf));
    }

    /// <summary>The Black-Scholes European call value.</summary>
    /// <param name="spot">The spot price.</param>
    /// <param name="strike">The strike price.</param>
    /// <param name="riskFreeRate">The continuously compounded rate.</param>
    /// <param name="volatility">The positive volatility.</param>
    /// <param name="time">The positive time to expiry.</param>
    /// <returns>The call value.</returns>
    public static double Call(
        double spot, double strike, double riskFreeRate, double volatility, double time)
    {
        var (d1, d2) = Parameters(spot, strike, riskFreeRate, volatility, time);
        return (spot * NormalCdf(d1)) - (strike * Math.Exp(-riskFreeRate * time) * NormalCdf(d2));
    }

    /// <summary>The Black-Scholes European put value.</summary>
    /// <param name="spot">The spot price.</param>
    /// <param name="strike">The strike price.</param>
    /// <param name="riskFreeRate">The continuously compounded rate.</param>
    /// <param name="volatility">The positive volatility.</param>
    /// <param name="time">The positive time to expiry.</param>
    /// <returns>The put value.</returns>
    public static double Put(
        double spot, double strike, double riskFreeRate, double volatility, double time)
    {
        var (d1, d2) = Parameters(spot, strike, riskFreeRate, volatility, time);
        return (strike * Math.Exp(-riskFreeRate * time) * NormalCdf(-d2)) - (spot * NormalCdf(-d1));
    }

    private static (double D1, double D2) Parameters(
        double spot, double strike, double rate, double volatility, double time)
    {
        if (spot <= 0 || strike <= 0 || volatility <= 0 || time <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spot));
        }

        var d1 = (Math.Log(spot / strike) + ((rate + (0.5 * volatility * volatility)) * time))
            / (volatility * Math.Sqrt(time));
        return (d1, d1 - (volatility * Math.Sqrt(time)));
    }
}

/// <summary>Multi-attribute weighted-sum, dominance and Pareto-front decisions.</summary>
public static class MultiAttributeDecision
{
    /// <summary>The normalized weighted sum of attribute values.</summary>
    /// <param name="values">The alternative's attribute values.</param>
    /// <param name="weights">The nonnegative weights.</param>
    /// <returns>The weighted score.</returns>
    public static double WeightedSum(IReadOnlyList<double> values, IReadOnlyList<double> weights)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(weights);
        if (values.Count == 0 || values.Count != weights.Count || weights.Any(weight => weight < 0))
        {
            throw new ArgumentException("Values and nonnegative weights must be nonempty and equally sized.");
        }

        var totalWeight = weights.Sum();
        if (totalWeight <= 0)
        {
            throw new ArgumentException("Weights must have positive total weight.", nameof(weights));
        }

        var sum = 0.0;
        for (var index = 0; index < values.Count; index++)
        {
            sum += values[index] * weights[index];
        }

        return sum / totalWeight;
    }

    /// <summary>Checks Pareto dominance (all attributes at least as good, one strictly better).</summary>
    /// <param name="first">The candidate dominating alternative.</param>
    /// <param name="second">The dominated alternative.</param>
    /// <returns>True when first Pareto-dominates second.</returns>
    public static bool Dominates(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.Count == 0 || first.Count != second.Count)
        {
            throw new ArgumentException("Alternatives must be nonempty and equally sized.");
        }

        var strictlyBetter = false;
        for (var index = 0; index < first.Count; index++)
        {
            if (first[index] < second[index])
            {
                return false;
            }

            strictlyBetter |= first[index] > second[index];
        }

        return strictlyBetter;
    }

    /// <summary>Returns indices of alternatives not dominated by any other alternative.</summary>
    /// <param name="alternatives">The attribute vectors.</param>
    /// <returns>The Pareto-front indices.</returns>
    public static int[] ParetoFront(IReadOnlyList<double[]> alternatives)
    {
        ArgumentNullException.ThrowIfNull(alternatives);
        if (alternatives.Count == 0)
        {
            throw new ArgumentException("At least one alternative is required.", nameof(alternatives));
        }

        var front = new List<int>();
        for (var candidate = 0; candidate < alternatives.Count; candidate++)
        {
            var dominated = false;
            for (var other = 0; other < alternatives.Count; other++)
            {
                if (other != candidate && Dominates(alternatives[other], alternatives[candidate]))
                {
                    dominated = true;
                    break;
                }
            }

            if (!dominated)
            {
                front.Add(candidate);
            }
        }

        return [.. front];
    }
}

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
