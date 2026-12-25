using DSAExperimentation.Operations.Measures;

namespace DSAExperimentation.Domain.Science.Economics;

/// <summary>Closed-form Black-Scholes call/put pricing and put-call parity.</summary>
public static class BlackScholes
{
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
        return (spot * StandardNormal.Cumulative(d1)) - (strike * Math.Exp(-riskFreeRate * time) * StandardNormal.Cumulative(d2));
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
        return (strike * Math.Exp(-riskFreeRate * time) * StandardNormal.Cumulative(-d2)) - (spot * StandardNormal.Cumulative(-d1));
    }

    private static (double D1, double D2) Parameters(
        double spot, double strike, double rate, double volatility, double time)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spot);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(strike);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volatility);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(time);

        var d1 = (Math.Log(spot / strike) + ((rate + (0.5 * volatility * volatility)) * time))
            / (volatility * Math.Sqrt(time));
        return (d1, d1 - (volatility * Math.Sqrt(time)));
    }
}
