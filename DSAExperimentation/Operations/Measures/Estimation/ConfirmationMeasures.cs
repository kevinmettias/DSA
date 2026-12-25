using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Finite Bayesian confirmation measures for hypothesis/evidence pairs.</summary>
public static class ConfirmationMeasures
{
    /// <summary>The posterior probability P(H|E) from prior and likelihoods.</summary>
    /// <param name="priorH">The prior P(H).</param>
    /// <param name="likelihoodH">P(E|H).</param>
    /// <param name="likelihoodNotH">P(E|¬H).</param>
    /// <returns>The posterior P(H|E).</returns>
    public static UnitInterval Posterior(UnitInterval priorH, UnitInterval likelihoodH, UnitInterval likelihoodNotH)
    {
        var evidence = priorH.Mixture(likelihoodH, likelihoodNotH);
        if (evidence <= 0)
        {
            throw new ArgumentException("Evidence must have positive probability.");
        }

        return UnitInterval.Share(priorH * likelihoodH, evidence);
    }

    /// <summary>The difference confirmation measure P(H|E) − P(H).</summary>
    /// <param name="priorH">The prior P(H).</param>
    /// <param name="likelihoodH">P(E|H).</param>
    /// <param name="likelihoodNotH">P(E|¬H).</param>
    /// <returns>The confirmation increment.</returns>
    public static double Difference(UnitInterval priorH, UnitInterval likelihoodH, UnitInterval likelihoodNotH) =>
        Posterior(priorH, likelihoodH, likelihoodNotH) - priorH;

    /// <summary>The log-likelihood ratio log(P(E|H)/P(E|¬H)).</summary>
    /// <param name="likelihoodH">P(E|H), positive.</param>
    /// <param name="likelihoodNotH">P(E|¬H), positive.</param>
    /// <returns>The log-likelihood ratio.</returns>
    public static double LogLikelihoodRatio(UnitInterval likelihoodH, UnitInterval likelihoodNotH)
    {
        if (likelihoodH <= 0 || likelihoodNotH <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(likelihoodH));
        }

        return Math.Log(likelihoodH / likelihoodNotH);
    }
}
