namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Bayes' rule for a binary hypothesis test.</summary>
public static class BayesRule
{
    /// <summary>The posterior probability of a hypothesis from a prior and a two-outcome likelihood.</summary>
    /// <param name="prior">The prior probability of the hypothesis in [0, 1].</param>
    /// <param name="sensitivity">P(positive | hypothesis).</param>
    /// <param name="falsePositive">P(positive | not hypothesis).</param>
    /// <returns>The posterior P(hypothesis | positive).</returns>
    public static double Posterior(double prior, double sensitivity, double falsePositive)
    {
        if (prior < 0.0 || prior > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(prior));
        }

        if (sensitivity < 0.0 || sensitivity > 1.0 || falsePositive < 0.0 || falsePositive > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(sensitivity), "Likelihoods must be probabilities.");
        }

        var numerator = prior * sensitivity;
        var denominator = numerator + ((1.0 - prior) * falsePositive);
        return denominator == 0.0 ? 0.0 : numerator / denominator;
    }
}
