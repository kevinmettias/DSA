namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Finite Bayesian confirmation measures for hypothesis/evidence pairs.</summary>
public static class ConfirmationMeasures
{
    /// <summary>The posterior probability P(H|E) from prior and likelihoods.</summary>
    /// <param name="priorH">The prior P(H) in [0, 1].</param>
    /// <param name="likelihoodH">P(E|H) in [0, 1].</param>
    /// <param name="likelihoodNotH">P(E|¬H) in [0, 1].</param>
    /// <returns>The posterior P(H|E).</returns>
    public static double Posterior(double priorH, double likelihoodH, double likelihoodNotH)
    {
        ValidateProbability(priorH, nameof(priorH));
        ValidateProbability(likelihoodH, nameof(likelihoodH));
        ValidateProbability(likelihoodNotH, nameof(likelihoodNotH));
        var denominator = (priorH * likelihoodH) + ((1 - priorH) * likelihoodNotH);
        if (denominator <= 0)
        {
            throw new ArgumentException("Evidence must have positive probability.");
        }

        return (priorH * likelihoodH) / denominator;
    }

    /// <summary>The difference confirmation measure P(H|E) − P(H).</summary>
    /// <param name="priorH">The prior P(H).</param>
    /// <param name="likelihoodH">P(E|H).</param>
    /// <param name="likelihoodNotH">P(E|¬H).</param>
    /// <returns>The confirmation increment.</returns>
    public static double Difference(double priorH, double likelihoodH, double likelihoodNotH) =>
        Posterior(priorH, likelihoodH, likelihoodNotH) - priorH;

    /// <summary>The log-likelihood ratio log(P(E|H)/P(E|¬H)).</summary>
    /// <param name="likelihoodH">P(E|H), positive.</param>
    /// <param name="likelihoodNotH">P(E|¬H), positive.</param>
    /// <returns>The log-likelihood ratio.</returns>
    public static double LogLikelihoodRatio(double likelihoodH, double likelihoodNotH)
    {
        if (likelihoodH <= 0 || likelihoodNotH <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(likelihoodH));
        }

        return Math.Log(likelihoodH / likelihoodNotH);
    }

    private static void ValidateProbability(double value, string name)
    {
        if (double.IsNaN(value) || value < 0 || value > 1)
        {
            throw new ArgumentOutOfRangeException(name);
        }
    }
}
