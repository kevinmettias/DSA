namespace DSAExperimentation.Domain.Mathematics.Measure;

// The bound inverts U20's Fisher information.
/// <summary>The Cramer-Rao variance lower bound.</summary>
public static class CramerRao
{
    /// <summary>The Cramer-Rao variance lower bound, the reciprocal of the scalar Fisher information.</summary>
    /// <param name="fisherInformation">The positive scalar Fisher information.</param>
    /// <returns>One divided by the Fisher information.</returns>
    public static double CramerRaoBound(double fisherInformation)
    {
        if (fisherInformation <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fisherInformation));
        }

        return 1.0 / fisherInformation;
    }

    /// <summary>The Bernoulli Cramer-Rao bound from U20's Fisher information at a natural parameter.</summary>
    /// <param name="naturalParameter">The Bernoulli natural parameter theta.</param>
    /// <returns>The bound 1 / (p(1-p)).</returns>
    public static double BernoulliCramerRaoBound(double naturalParameter) =>
        CramerRaoBound(BernoulliFamily.BernoulliFisherInformation(naturalParameter)[0][0]);
}
