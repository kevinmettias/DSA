namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Which of several signals was sent, judged by how likely each makes what was received.</summary>
public static class Detection
{
    /// <summary>The signal under which what was received is likeliest.</summary>
    /// <param name="likelihoods">For each signal, how likely it makes what was received.</param>
    /// <returns>The place of the signal, the first of several that are as good.</returns>
    public static int MaximumLikelihood(IReadOnlyList<double> likelihoods)
    {
        ArgumentNullException.ThrowIfNull(likelihoods);

        if (likelihoods.Count == 0 || likelihoods.Any(likelihood => !(likelihood >= 0)))
        {
            throw new ArgumentException("There must be a signal, and no likelihood is negative.", nameof(likelihoods));
        }

        return Enumerable.Range(0, likelihoods.Count).MaxBy(signal => likelihoods[signal]);
    }

    // The chance of a signal after the reception is its prior times its likelihood, over a sum that is the same for all of
    // them. Taking the largest is wrong least often.
    /// <summary>The signal that was sent with the greatest chance.</summary>
    /// <param name="priors">For each signal, how often it is sent.</param>
    /// <param name="likelihoods">For each signal, how likely it makes what was received.</param>
    /// <returns>The place of the signal, the first of several that are as good.</returns>
    public static int MaximumAposteriori(IReadOnlyList<double> priors, IReadOnlyList<double> likelihoods)
    {
        ArgumentNullException.ThrowIfNull(priors);
        ArgumentNullException.ThrowIfNull(likelihoods);

        if (priors.Count != likelihoods.Count || priors.Any(prior => !(prior is >= 0 and <= 1)))
        {
            throw new ArgumentException("Each signal needs a prior from 0 to 1.", nameof(priors));
        }

        return MaximumLikelihood([.. priors.Zip(likelihoods, (prior, likelihood) => prior * likelihood)]);
    }
}
