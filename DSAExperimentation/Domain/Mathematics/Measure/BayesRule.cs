namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>What is known about several hypotheses, before and after something is seen.</summary>
public static class BayesRule
{
    /// <summary>The chances of the hypotheses once something was seen.</summary>
    /// <param name="prior">The chance of each hypothesis before.</param>
    /// <param name="likelihoods">For each hypothesis, how likely it makes what was seen.</param>
    /// <returns>The chance of each hypothesis after.</returns>
    /// <exception cref="ArgumentException">No hypothesis that had a chance allows what was seen, so none is left.</exception>
    public static double[] Posterior(IReadOnlyList<double> prior, IReadOnlyList<double> likelihoods)
    {
        FiniteLaw.Require(prior, nameof(prior));
        ArgumentNullException.ThrowIfNull(likelihoods);

        if (likelihoods.Count != prior.Count || likelihoods.Any(likelihood => !(likelihood >= 0 && double.IsFinite(likelihood))))
        {
            throw new ArgumentException("Each hypothesis needs a likelihood, which is not negative.", nameof(likelihoods));
        }

        // Only the ratios of the likelihoods matter. Dividing by the largest keeps the products from falling below the
        // smallest number when all of them are tiny.
        var largest = likelihoods.Where((_, hypothesis) => prior[hypothesis] > 0).Max();

        if (largest <= 0)
        {
            throw new ArgumentException("What was seen is impossible under every hypothesis.", nameof(likelihoods));
        }

        double[] joint = [.. prior.Zip(likelihoods, (chance, likelihood) => chance > 0 ? chance * (likelihood / largest) : 0)];
        var total = joint.Sum();

        return [.. joint.Select(chance => chance / total)];
    }

    // The likelihood of a long series is smaller than any number, so its logarithm is kept. The chances themselves cannot be
    // carried from one outcome to the next: a hypothesis that the first outcomes speak against would fall to 0, and could not
    // recover when the later ones speak for it.
    /// <summary>The chances of the hypotheses after a series of independent outcomes.</summary>
    /// <param name="prior">The chance of each hypothesis before.</param>
    /// <param name="chances">For each hypothesis, the chance that it gives each outcome.</param>
    /// <param name="outcomes">The outcomes seen, in any order.</param>
    /// <returns>The chance of each hypothesis after.</returns>
    /// <exception cref="ArgumentException">No hypothesis that had a chance allows the outcomes.</exception>
    public static double[] Posterior(
        IReadOnlyList<double> prior, IReadOnlyList<IReadOnlyList<double>> chances, IEnumerable<int> outcomes)
    {
        FiniteLaw.Require(prior, nameof(prior));
        ArgumentNullException.ThrowIfNull(chances);
        ArgumentNullException.ThrowIfNull(outcomes);
        ArgumentOutOfRangeException.ThrowIfNotEqual(chances.Count, prior.Count);

        foreach (var law in chances)
        {
            FiniteLaw.Require(law, nameof(chances));
        }

        KeyValuePair<int, int>[] counts = [.. outcomes.CountBy(outcome => outcome)];
        double[] logarithms = [.. chances.Select(law => counts.Sum(seen => seen.Value * Math.Log(law[seen.Key])))];
        var largest = logarithms.Where((_, hypothesis) => prior[hypothesis] > 0).Max();

        // When nothing is possible, the difference of two endless logarithms would be no number.
        return Posterior(prior, [.. logarithms.Select(own => double.IsNegativeInfinity(own) ? 0 : Math.Exp(Math.Min(own - largest, 0)))]);
    }
}
