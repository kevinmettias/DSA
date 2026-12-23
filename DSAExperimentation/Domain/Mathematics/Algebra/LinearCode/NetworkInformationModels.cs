namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Finite network-information capacity and cut-set witnesses.</summary>
public static class NetworkInformationModels
{
    /// <summary>The Gaussian multiple-access sum capacity 1/2 log₂(1 + (√P₁+√P₂)²/N).</summary>
    /// <param name="firstPower">User 1 power, nonnegative.</param>
    /// <param name="secondPower">User 2 power, nonnegative.</param>
    /// <param name="noiseVariance">Noise variance, positive.</param>
    /// <returns>The sum capacity in bits per channel use.</returns>
    public static double GaussianMacSumCapacity(
        double firstPower, double secondPower, double noiseVariance)
    {
        if (firstPower < 0 || secondPower < 0 || noiseVariance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noiseVariance));
        }

        var amplitude = Math.Sqrt(firstPower) + Math.Sqrt(secondPower);
        return 0.5 * Math.Log2(1 + (amplitude * amplitude) / noiseVariance);
    }

    /// <summary>The single-user corner rate 1/2 log₂(1 + P/N) of a Gaussian MAC.</summary>
    /// <param name="power">The user's power, nonnegative.</param>
    /// <param name="noiseVariance">Noise variance, positive.</param>
    /// <returns>The rate in bits per channel use.</returns>
    public static double GaussianMacCornerRate(double power, double noiseVariance)
    {
        if (power < 0 || noiseVariance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noiseVariance));
        }

        return 0.5 * Math.Log2(1 + power / noiseVariance);
    }

    /// <summary>The two-hop relay cut-set capacity min(C_source→relay, C_relay→destination).</summary>
    /// <param name="sourceRelayCapacity">The first-hop capacity.</param>
    /// <param name="relayDestinationCapacity">The second-hop capacity.</param>
    /// <returns>The cut-set upper bound.</returns>
    public static double RelayCutSetBound(double sourceRelayCapacity, double relayDestinationCapacity)
    {
        if (sourceRelayCapacity < 0 || relayDestinationCapacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sourceRelayCapacity));
        }

        return Math.Min(sourceRelayCapacity, relayDestinationCapacity);
    }
}
