namespace DSAExperimentation.Domain.Mathematics.Measure;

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
