using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Operations.Measures;

/// <summary>Concentration inequalities: Markov, Chebyshev, Chernoff and Hoeffding bounds.</summary>
public static class Concentration
{
    /// <summary>Markov's inequality P(X ≥ a) ≤ E[X]/a for nonnegative X.</summary>
    /// <param name="expectation">The nonnegative mean.</param>
    /// <param name="threshold">The positive threshold.</param>
    /// <returns>The upper bound.</returns>
    public static double Markov(double expectation, double threshold)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(expectation);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threshold);
        return Math.Min(1.0, expectation / threshold);
    }

    /// <summary>Chebyshev's inequality P(|X − μ| ≥ d) ≤ Var(X)/d².</summary>
    /// <param name="variance">The nonnegative variance.</param>
    /// <param name="deviation">The positive deviation.</param>
    /// <returns>The upper bound.</returns>
    public static double Chebyshev(double variance, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(variance);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviation);
        return Math.Min(1.0, variance / (deviation * deviation));
    }

    /// <summary>The Chernoff upper tail exp(−n D(p + δ ‖ p)) for the empirical mean of Bernoulli(p).</summary>
    /// <param name="samples">The number of trials.</param>
    /// <param name="probability">The success probability in (0, 1).</param>
    /// <param name="deviation">The positive deviation in (0, 1 − p).</param>
    /// <returns>The upper-tail bound.</returns>
    public static double ChernoffBernoulli(int samples, UnitInterval probability, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviation);
        var shifted = new UnitInterval(probability + deviation);

        return Math.Min(1.0, Math.Exp(-samples * LargeDeviations.RateFunction(shifted, probability)));
    }

    /// <summary>Hoeffding's bound 2 exp(−2 n δ² / range²) for the sample mean of bounded variables.</summary>
    /// <param name="samples">The sample count.</param>
    /// <param name="rangeWidth">The range width b − a.</param>
    /// <param name="deviation">The positive deviation from the mean.</param>
    /// <returns>The two-sided tail upper bound.</returns>
    public static double Hoeffding(int samples, double rangeWidth, double deviation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rangeWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviation);
        return Math.Min(1.0, 2.0 * Math.Exp(-2.0 * samples * deviation * deviation / (rangeWidth * rangeWidth)));
    }
}
