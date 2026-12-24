namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite natural exponential family log-partition gradient and Legendre duality.</summary>
public static class ExponentialFamilies
{
    /// <summary>Bernoulli log-partition A(θ) = log(1 + e^θ).</summary>
    /// <param name="theta">The natural parameter θ.</param>
    /// <returns>The log-partition value.</returns>
    public static double BernoulliLogPartition(double theta) => BernoulliFamily.BernoulliLogPartition(theta);

    /// <summary>The mean parameter μ(θ) = ∂A/∂θ = sigmoid(θ).</summary>
    /// <param name="theta">The natural parameter θ.</param>
    /// <returns>The mean μ.</returns>
    public static double BernoulliMean(double theta) => BernoulliFamily.BernoulliProbability(theta);

    /// <summary>The Legendre conjugate A*(μ) = μ log μ + (1−μ) log(1−μ).</summary>
    /// <param name="mean">The mean parameter μ in (0, 1).</param>
    /// <returns>The conjugate value.</returns>
    public static double LegendreConjugate(double mean)
    {
        if (mean <= 0 || mean >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(mean));
        }

        return (mean * Math.Log(mean)) + ((1 - mean) * Math.Log(1 - mean));
    }
}
