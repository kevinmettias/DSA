using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Domain.Mathematics.Probability;

/// <summary>The risk vector of one decision rule under two truth parameters.</summary>
/// <param name="RuleIndex">The rule's index in the candidate list.</param>
/// <param name="FirstRisk">Expected loss under the first truth.</param>
/// <param name="SecondRisk">Expected loss under the second truth.</param>
public sealed record DecisionRuleRisk(int RuleIndex, double FirstRisk, double SecondRisk);

/// <summary>The Pareto order minimizing both components of a rule risk vector.</summary>
public readonly struct DecisionRuleRiskOrder : IParetoOrder<DecisionRuleRisk>
{
    /// <inheritdoc/>
    public static bool IsDominantOver(DecisionRuleRisk first, DecisionRuleRisk second) =>
        first.FirstRisk <= second.FirstRisk
        && first.SecondRisk <= second.SecondRisk
        && (first.FirstRisk < second.FirstRisk || first.SecondRisk < second.SecondRisk);
}

// Finite statistical inference over U6 distributions and U20 information geometry: likelihood is the
// product of observation probabilities, maximum likelihood selects the maximizing parameter, the
// likelihood-ratio statistic doubles the log-likelihood gap between the full and restricted families,
// sufficiency compares likelihood ratios across equal-statistic samples, admissibility runs the
// Pareto frontier over expected-loss risk vectors, and the Cramer-Rao bound inverts Fisher information.
/// <summary>Finite maximum-likelihood, sufficiency, likelihood-ratio and admissibility engines.</summary>
public static class StatisticalInference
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
        var bestLikelihood = Likelihood(experiment, best, sample);

        for (var index = 1; index < experiment.Parameters.Count; index++)
        {
            var candidate = experiment.Parameters[index];
            var likelihood = Likelihood(experiment, candidate, sample);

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
        var full = fullParameters.Max(parameter => Likelihood(experiment, parameter, sample));
        var restricted = restrictedParameters.Max(parameter => Likelihood(experiment, parameter, sample));

        if (full <= 0 || restricted <= 0)
        {
            throw new InvalidOperationException("Likelihood-ratio requires positive likelihoods.");
        }

        return 2.0 * (Math.Log(full) - Math.Log(restricted));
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
                if (Math.Abs(statistic(samples[left]) - statistic(samples[right])) > Tolerance)
                {
                    continue;
                }

                var baseline = Likelihood(experiment, experiment.Parameters[0], samples[left])
                    / Likelihood(experiment, experiment.Parameters[0], samples[right]);

                for (var parameter = 1; parameter < experiment.Parameters.Count; parameter++)
                {
                    var ratio = Likelihood(experiment, experiment.Parameters[parameter], samples[left])
                        / Likelihood(experiment, experiment.Parameters[parameter], samples[right]);

                    if (Math.Abs(ratio - baseline) > Tolerance)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Returns the indices of decision rules on the Pareto frontier of expected-loss risk.</summary>
    /// <typeparam name="TParameter">The parameter type.</typeparam>
    /// <param name="experiment">The experiment.</param>
    /// <param name="rules">The candidate decision rules.</param>
    /// <param name="firstTruth">The first truth parameter.</param>
    /// <param name="secondTruth">The second truth parameter.</param>
    /// <returns>The admissible rule indices in admission order.</returns>
    public static int[] AdmissibleRules<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        IReadOnlyList<IDecisionRule<TParameter>> rules,
        TParameter firstTruth,
        TParameter secondTruth)
    {
        ArgumentNullException.ThrowIfNull(experiment);
        ArgumentNullException.ThrowIfNull(rules);
        var frontier = new ParetoFrontier<DecisionRuleRisk, DecisionRuleRiskOrder>();

        for (var index = 0; index < rules.Count; index++)
        {
            var firstRisk = ExpectedLoss(experiment, rules[index], firstTruth);
            var secondRisk = ExpectedLoss(experiment, rules[index], secondTruth);
            frontier.TryAdd(new DecisionRuleRisk(index, firstRisk, secondRisk));
        }

        return [.. frontier.Candidates.Select(candidate => candidate.RuleIndex)];
    }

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
        CramerRaoBound(InformationGeometry.BernoulliFisherInformation(naturalParameter)[0][0]);

    private static double ExpectedLoss<TParameter>(
        IStatisticalExperiment<TParameter> experiment,
        IDecisionRule<TParameter> rule,
        TParameter truth)
    {
        var distribution = experiment.DistributionAt(truth);
        var risk = 0.0;

        for (var index = 0; index < distribution.Count; index++)
        {
            var observation = distribution.OutcomeAt(index);
            var estimate = rule.Estimate([observation]);
            risk += distribution.ProbabilityOf(index) * experiment.Loss(estimate, truth);
        }

        return risk;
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
