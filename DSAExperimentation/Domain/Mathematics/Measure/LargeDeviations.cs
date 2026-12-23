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
        if (probability <= 0 || probability >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        return Math.Log((1 - probability) + (probability * Math.Exp(theta)));
    }

    /// <summary>The Cramér rate function sup_θ (θ x − log M(θ)) evaluated numerically.</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The large-deviation rate.</returns>
    public static double LegendreRate(double mean, double probability)
    {
        if (mean <= 0 || mean >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        var best = double.NegativeInfinity;
        for (var step = -600; step <= 600; step++)
        {
            var theta = step / 20.0;
            var value = (theta * mean) - LogMomentGenerator(theta, probability);
            if (value > best)
            {
                best = value;
            }
        }

        return best;
    }

    /// <summary>The closed-form Bernoulli rate x log(x/p) + (1−x) log((1−x)/(1−p)).</summary>
    /// <param name="mean">The empirical mean x in (0, 1).</param>
    /// <param name="probability">The success probability p in (0, 1).</param>
    /// <returns>The rate value.</returns>
    public static double RateFunction(double mean, double probability)
    {
        if (mean <= 0 || mean >= 1 || probability <= 0 || probability >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        return (mean * Math.Log(mean / probability))
            + ((1 - mean) * Math.Log((1 - mean) / (1 - probability)));
    }
}
