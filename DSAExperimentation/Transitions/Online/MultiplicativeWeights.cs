namespace DSAExperimentation.Transitions.Online;

/// <summary>Multiplicative-weights experts with regret comparison to the best expert.</summary>
public static class MultiplicativeWeights
{
    /// <summary>Runs hedge/MWU over expert losses in [0, 1].</summary>
    /// <param name="expertLosses">Losses indexed [round][expert].</param>
    /// <param name="eta">The learning rate.</param>
    /// <returns>The cumulative algorithm loss and the best expert's loss.</returns>
    public static (double AlgorithmLoss, double BestExpertLoss) Run(double[][] expertLosses, double eta)
    {
        ArgumentNullException.ThrowIfNull(expertLosses);

        if (expertLosses.Length == 0)
        {
            return (0, 0);
        }

        var experts = expertLosses[0].Length;
        var weights = Enumerable.Repeat(1.0, experts).ToArray();
        var algorithmLoss = 0.0;
        var expertTotals = new double[experts];

        foreach (var round in expertLosses)
        {
            var totalWeight = weights.Sum();
            var distribution = weights.Select(weight => weight / totalWeight).ToArray();

            for (var expert = 0; expert < experts; expert++)
            {
                algorithmLoss += distribution[expert] * round[expert];
                expertTotals[expert] += round[expert];
                weights[expert] *= Math.Exp(-eta * round[expert]);
            }

            var normalizer = weights.Sum();

            for (var expert = 0; expert < experts; expert++)
            {
                weights[expert] /= normalizer;
            }
        }

        return (algorithmLoss, expertTotals.Min());
    }
}
