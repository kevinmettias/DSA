namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Binary hypothesis decisions by ML, MAP and Neyman-Pearson likelihood ratio.</summary>
public static class Detection
{
    /// <summary>Maximum-likelihood decision between two hypotheses.</summary>
    /// <param name="likelihoodZero">The likelihood under hypothesis zero.</param>
    /// <param name="likelihoodOne">The likelihood under hypothesis one.</param>
    /// <returns>One when the likelihood under hypothesis one is at least that under zero, otherwise zero.</returns>
    public static int MaximumLikelihood(double likelihoodZero, double likelihoodOne)
    {
        ValidateLikelihood(likelihoodZero, nameof(likelihoodZero));
        ValidateLikelihood(likelihoodOne, nameof(likelihoodOne));
        return likelihoodOne >= likelihoodZero ? 1 : 0;
    }

    /// <summary>Maximum-a-posteriori decision between two hypotheses.</summary>
    /// <param name="priorOne">The prior probability of hypothesis one in [0, 1].</param>
    /// <param name="likelihoodZero">The likelihood under hypothesis zero.</param>
    /// <param name="likelihoodOne">The likelihood under hypothesis one.</param>
    /// <returns>One when the posterior of hypothesis one is at least that of zero.</returns>
    public static int MaximumAposteriori(double priorOne, double likelihoodZero, double likelihoodOne)
    {
        if (double.IsNaN(priorOne) || priorOne < 0 || priorOne > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(priorOne));
        }

        ValidateLikelihood(likelihoodZero, nameof(likelihoodZero));
        ValidateLikelihood(likelihoodOne, nameof(likelihoodOne));
        return priorOne * likelihoodOne >= (1 - priorOne) * likelihoodZero ? 1 : 0;
    }

    /// <summary>Neyman-Pearson likelihood-ratio threshold test.</summary>
    /// <param name="likelihoodRatio">The alternative-over-null likelihood ratio.</param>
    /// <param name="threshold">The decision threshold.</param>
    /// <returns>True when the alternative is selected.</returns>
    public static bool NeymanPearson(double likelihoodRatio, double threshold) => likelihoodRatio >= threshold;

    private static void ValidateLikelihood(double likelihood, string name)
    {
        if (double.IsNaN(likelihood) || likelihood < 0)
        {
            throw new ArgumentOutOfRangeException(name);
        }
    }
}
