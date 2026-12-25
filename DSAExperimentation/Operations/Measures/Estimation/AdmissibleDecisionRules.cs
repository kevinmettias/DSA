using DSAExperimentation.Relations.Orders.Frontiers;

namespace DSAExperimentation.Operations.Measures.Estimation;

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

// Admissibility runs the Pareto frontier over expected-loss risk vectors.
/// <summary>The decision rules on the Pareto frontier of expected-loss risk.</summary>
public static class AdmissibleDecisionRules
{
    private const double SameRisk = 1e-12;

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
        var firstRisks = new List<double>();
        var secondRisks = new List<double>();

        for (var index = 0; index < rules.Count; index++)
        {
            var firstRisk = Shared(firstRisks, ExpectedLoss(experiment, rules[index], firstTruth));
            var secondRisk = Shared(secondRisks, ExpectedLoss(experiment, rules[index], secondTruth));
            frontier.TryAdd(new DecisionRuleRisk(index, firstRisk, secondRisk));
        }

        return [.. frontier.Candidates.Select(candidate => candidate.RuleIndex)];
    }

    // Two rules with the same risk can add it up from different terms and get results that differ in the last digits, and
    // one would then count as better. A risk that agrees with an earlier one to twelve digits takes its value.
    private static double Shared(List<double> risks, double risk)
    {
        var index = risks.FindIndex(other => Math.Abs(other - risk) <= SameRisk * Math.Max(Math.Abs(other), Math.Abs(risk)));
        if (index >= 0)
        {
            return risks[index];
        }

        risks.Add(risk);

        return risk;
    }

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
}
