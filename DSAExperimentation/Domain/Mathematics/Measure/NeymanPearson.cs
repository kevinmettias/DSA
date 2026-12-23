namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The Neyman-Pearson likelihood-ratio decision rule.</summary>
public static class NeymanPearson
{
    /// <summary>Rejects the null when the likelihood ratio reaches the threshold.</summary>
    /// <param name="likelihoodRatio">The likelihood ratio under the alternative over the null.</param>
    /// <param name="threshold">The decision threshold.</param>
    /// <returns>True when the alternative is selected.</returns>
    public static bool RejectNull(double likelihoodRatio, double threshold) => likelihoodRatio >= threshold;
}
