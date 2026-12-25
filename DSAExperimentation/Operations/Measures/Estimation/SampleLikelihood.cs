namespace DSAExperimentation.Operations.Measures.Estimation;

// Likelihood is the product of observation probabilities, maximum likelihood selects the maximizing
// parameter, the likelihood-ratio statistic doubles the log-likelihood gap between the full and restricted
// families, and sufficiency compares likelihood ratios across equal-statistic samples. Every comparison is
// made on logarithms, because a product of a few thousand probabilities is below the smallest double.
/// <summary>The likelihood of a finite sample: maximum likelihood, likelihood ratio and sufficiency.</summary>
public static class SampleLikelihood
{
    private const double Tolerance = 1e-12;

    /// <summary>Computes the likelihood of a sample as the product of its outcome probabilities.</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="parameter">The parameter values.</param>
    /// <param name="sample">The observed outcomes.</param>
    /// <returns>The likelihood.</returns>
    public static double Likelihood<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        TParameter parameter,
        IReadOnlyList<int> sample)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        ArgumentNullException.ThrowIfNull(sample);
        var distribution = experiment.DistributionAt(parameter);
        var likelihood = 1.0;

        foreach (var observation in sample)
        {
            likelihood *= ProbabilityOfOutcome(distribution, observation);
        }

        return likelihood;
    }

    /// <summary>Computes the natural logarithm of a sample's likelihood without forming the product.</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="parameter">The parameter values.</param>
    /// <param name="sample">The observed outcomes.</param>
    /// <returns>The log-likelihood, negative infinity when the parameter rules the sample out.</returns>
    public static double LogLikelihood<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        TParameter parameter,
        IReadOnlyList<int> sample)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        ArgumentNullException.ThrowIfNull(sample);
        var distribution = experiment.DistributionAt(parameter);
        return sample.Sum(observation => Math.Log(ProbabilityOfOutcome(distribution, observation)));
    }

    /// <summary>Finds the parameter maximizing the sample likelihood.</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="sample">The observed outcomes.</param>
    /// <returns>The first parameter attaining the maximum likelihood.</returns>
    public static TParameter MaximumLikelihood<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        IReadOnlyList<int> sample)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        var best = experiment.Parameters[0];
        var bestLikelihood = LogLikelihood(experiment, best, sample);

        for (var index = 1; index < experiment.Parameters.Count; index++)
        {
            var candidate = experiment.Parameters[index];
            var likelihood = LogLikelihood(experiment, candidate, sample);

            if (likelihood > bestLikelihood)
            {
                best = candidate;
                bestLikelihood = likelihood;
            }
        }

        return best;
    }

    /// <summary>Computes the likelihood-ratio statistic 2(log L(full) - log L(restricted)).</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="fullParameters">The unrestricted parameter set.</param>
    /// <param name="restrictedParameters">The null-restricted parameter set.</param>
    /// <param name="sample">The observed outcomes.</param>
    /// <returns>The likelihood-ratio statistic, nonnegative.</returns>
    public static double LikelihoodRatioStatistic<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        IReadOnlyList<TParameter> fullParameters,
        IReadOnlyList<TParameter> restrictedParameters,
        IReadOnlyList<int> sample)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        ArgumentNullException.ThrowIfNull(fullParameters);
        ArgumentNullException.ThrowIfNull(restrictedParameters);
        var full = fullParameters.Max(parameter => LogLikelihood(experiment, parameter, sample));
        var restricted = restrictedParameters.Max(parameter => LogLikelihood(experiment, parameter, sample));

        if (double.IsNegativeInfinity(full) || double.IsNegativeInfinity(restricted))
        {
            throw new InvalidOperationException("Likelihood-ratio requires positive likelihoods.");
        }

        return 2.0 * (full - restricted);
    }

    /// <summary>Checks whether a statistic is sufficient on the supplied samples.</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="statistic">The candidate statistic of a sample.</param>
    /// <param name="samples">The finite samples to compare pairwise.</param>
    /// <returns>True when equal-statistic samples have parameter-independent likelihood ratios.</returns>
    public static bool IsSufficient<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        Func<IReadOnlyList<int>, double> statistic,
        IReadOnlyList<IReadOnlyList<int>> samples)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        ArgumentNullException.ThrowIfNull(statistic);
        ArgumentNullException.ThrowIfNull(samples);

        for (var left = 0; left < samples.Count; left++)
        {
            for (var right = left + 1; right < samples.Count; right++)
            {
                if (Math.Abs(statistic(samples[left]) - statistic(samples[right])) <= Tolerance
                    && !HasConstantRatio(experiment, samples[left], samples[right]))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // A parameter that rules both samples out gives 0/0, which is no ratio, so it is passed over. One that
    // rules out a single sample gives a ratio of 0 or infinity, which only the same ratio can match.
    private static bool HasConstantRatio<TParameter>(
        IStatisticalExperiment<TParameter> experiment, IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        double? baseline = null;

        foreach (var parameter in experiment.Parameters)
        {
            var leftLog = LogLikelihood(experiment, parameter, left);
            var rightLog = LogLikelihood(experiment, parameter, right);

            if (double.IsNegativeInfinity(leftLog) && double.IsNegativeInfinity(rightLog))
            {
                continue;
            }

            var logRatio = leftLog - rightLog;
            baseline ??= logRatio;
            var rounding = double.IsFinite(logRatio) ? Tolerance * (1 + Math.Abs(leftLog) + Math.Abs(rightLog)) : 0;

            if (!logRatio.Equals(baseline.Value) && !(Math.Abs(logRatio - baseline.Value) <= rounding))
            {
                return false;
            }
        }

        return true;
    }

    private static double ProbabilityOfOutcome(IDistribution<int> distribution, int outcome)
    {
        for (var index = 0; index < distribution.Count; index++)
        {
            if (distribution.OutcomeAt(index) == outcome)
            {
                return distribution.ProbabilityOf(index);
            }
        }

        return 0.0;
    }
}
