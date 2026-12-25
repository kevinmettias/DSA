namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Bayesian credence update by conditionalization.</summary>
public static class BayesianConditioning
{
    /// <summary>Updates a prior credence distribution by likelihoods on finite worlds.</summary>
    /// <param name="prior">The prior probabilities, summing to one.</param>
    /// <param name="likelihood">The likelihood of the observation in each world.</param>
    /// <returns>The normalized posterior distribution.</returns>
    public static double[] Condition(double[] prior, double[] likelihood)
    {
        ArgumentNullException.ThrowIfNull(prior);
        ArgumentNullException.ThrowIfNull(likelihood);
        if (prior.Length == 0 || prior.Length != likelihood.Length)
        {
            throw new ArgumentException("Prior and likelihood must be nonempty and equally sized.");
        }

        var unnormalized = new double[prior.Length];
        var total = 0.0;
        for (var world = 0; world < prior.Length; world++)
        {
            if (prior[world] < 0 || likelihood[world] < 0)
            {
                throw new ArgumentException("Probabilities and likelihoods must be nonnegative.");
            }

            unnormalized[world] = prior[world] * likelihood[world];
            total += unnormalized[world];
        }

        if (total <= 0)
        {
            throw new ArgumentException("The observation must have positive probability.");
        }

        for (var world = 0; world < prior.Length; world++)
        {
            unnormalized[world] /= total;
        }

        return unnormalized;
    }
}
