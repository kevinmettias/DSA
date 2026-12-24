namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Bernoulli large-deviation rate function as the Legendre transform of the log-MGF.</summary>
public static class LargeDeviations
{
    /// <summary>The Bernoulli log moment-generating function log(1 − p + p e^θ).</summary>
    /// <param name="theta">The tilting parameter θ.</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The cumulant generating function.</returns>
    public static double LogMomentGenerator(double theta, double probability)
    {
        if (!(probability > 0 && probability < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        return theta > 0
            ? theta + Math.Log(probability + ((1 - probability) * Math.Exp(-theta)))
            : Math.Log((1 - probability) + (probability * Math.Exp(theta)));
    }

    /// <summary>The Cramér rate function sup_θ (θ x − log M(θ)) evaluated numerically.</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The large-deviation rate.</returns>
    public static double LegendreRate(double mean, double probability)
    {
        if (!(mean > 0 && mean < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        if (!(probability > 0 && probability < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        // The function is concave, and its slope at θ is the mean less the mean of the tilted distribution. That one grows
        // with θ, so halving an interval finds where the slope is zero. No two numbers that a double can hold strictly
        // between 0 and 1 need a tilt outside this interval.
        var (low, high) = (-1600.0, 1600.0);
        for (var middle = 0.0; low < middle && middle < high; middle = low + ((high - low) / 2))
        {
            var tilted = 1 / (1 + ((1 - probability) / probability * Math.Exp(-middle)));
            (low, high) = tilted < mean ? (middle, high) : (low, middle);
        }

        return (low * mean) - LogMomentGenerator(low, probability);
    }

    /// <summary>The closed-form Bernoulli rate x log(x/p) + (1−x) log((1−x)/(1−p)).</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The rate value.</returns>
    public static double RateFunction(double mean, double probability)
    {
        if (!(mean > 0 && mean < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        if (!(probability > 0 && probability < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        return (mean * Math.Log(mean / probability))
            + ((1 - mean) * Math.Log((1 - mean) / (1 - probability)));
    }
}
