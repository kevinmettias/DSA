namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Sample-complexity and concentration facts for PAC learning.</summary>
public static class PacLearning
{
    /// <summary>The uniform-convergence sample bound (8/eps^2)(d ln(16/eps) + 2 ln(2/delta)).</summary>
    /// <param name="epsilon">The accuracy parameter in (0, 1).</param>
    /// <param name="delta">The confidence parameter in (0, 1).</param>
    /// <param name="vcDimension">The VC dimension of the hypothesis class.</param>
    /// <returns>The sample size bound.</returns>
    public static double SampleBound(double epsilon, double delta, int vcDimension)
    {
        if (epsilon <= 0.0 || epsilon >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon), epsilon, "Epsilon must be in (0, 1).");
        }

        if (delta <= 0.0 || delta >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Delta must be in (0, 1).");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        return (8.0 / (epsilon * epsilon))
            * ((vcDimension * Math.Log(16.0 / epsilon)) + (2.0 * Math.Log(2.0 / delta)));
    }
}
