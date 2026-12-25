namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Finite model-selection criteria (AIC and BIC).</summary>
public static class ModelSelection
{
    /// <summary>The Akaike information criterion AIC = 2k − 2 ln L.</summary>
    /// <param name="parameterCount">The number of free parameters, nonnegative.</param>
    /// <param name="logLikelihood">The maximized log-likelihood.</param>
    /// <returns>The AIC value; lower is better.</returns>
    public static double Akaike(int parameterCount, double logLikelihood)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(parameterCount);
        return (2 * parameterCount) - (2 * logLikelihood);
    }

    /// <summary>The Bayesian information criterion BIC = k ln n − 2 ln L.</summary>
    /// <param name="parameterCount">The number of free parameters, nonnegative.</param>
    /// <param name="sampleCount">The number of observations, positive.</param>
    /// <param name="logLikelihood">The maximized log-likelihood.</param>
    /// <returns>The BIC value; lower is better.</returns>
    public static double Bayesian(int parameterCount, int sampleCount, double logLikelihood)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(parameterCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleCount);
        return (parameterCount * Math.Log(sampleCount)) - (2 * logLikelihood);
    }
}
