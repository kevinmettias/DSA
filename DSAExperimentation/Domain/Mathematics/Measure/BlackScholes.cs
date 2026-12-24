using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Closed-form Black-Scholes call/put pricing and put-call parity.</summary>
public static class BlackScholes
{
    private const double TailStart = 3.0;
    private const int TailTerms = 100;

    // Near the middle the density times x + x³/3 + x⁵/(3·5) + ... is the area from 0 to x. In the tails that would be the
    // difference of two numbers close to one half, so there Laplace's continued fraction gives the small area directly.
    /// <summary>The standard normal cumulative distribution function.</summary>
    /// <param name="value">The z-score.</param>
    /// <returns>Φ(value), with a small relative error also when it is close to 0.</returns>
    public static double NormalCdf(double value)
    {
        if (double.IsNaN(value))
        {
            return value;
        }

        var distance = Math.Abs(value);
        var density = Math.Exp(-value * value / 2) / Math.Sqrt(2 * Math.PI);

        if (distance >= TailStart)
        {
            var fraction = distance;
            for (var term = TailTerms; term > 0; term--)
            {
                fraction = distance + (term / fraction);
            }

            return value < 0 ? density / fraction : 1 - (density / fraction);
        }

        var (sum, power) = (value, value);
        for (var odd = 3; Math.Abs(power) > Binary64.MachineEpsilon * Math.Abs(sum); odd += 2)
        {
            power *= value * value / odd;
            sum += power;
        }

        return 0.5 + (density * sum);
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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spot);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(strike);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volatility);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(time);

        var d1 = (Math.Log(spot / strike) + ((rate + (0.5 * volatility * volatility)) * time))
            / (volatility * Math.Sqrt(time));
        return (d1, d1 - (volatility * Math.Sqrt(time)));
    }
}
