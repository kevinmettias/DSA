namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The von Neumann-Morgenstern expected utility of a finite lottery.</summary>
public static class ExpectedUtility
{
    /// <summary>The expected utility sum of utilities times probabilities.</summary>
    /// <param name="utilities">The outcome utilities.</param>
    /// <param name="probabilities">The outcome probabilities summing to one.</param>
    /// <returns>The expected utility.</returns>
    public static double Value(IReadOnlyList<double> utilities, IReadOnlyList<double> probabilities)
    {
        ArgumentNullException.ThrowIfNull(utilities);
        ArgumentNullException.ThrowIfNull(probabilities);
        if (utilities.Count != probabilities.Count || utilities.Count == 0)
        {
            throw new ArgumentException("Utilities and probabilities must be nonempty and equally sized.");
        }

        var total = 0.0;
        for (var index = 0; index < utilities.Count; index++)
        {
            total += utilities[index] * probabilities[index];
        }

        return total;
    }

    /// <summary>The vNM theorem: rational lottery preferences maximise expected utility.</summary>
    public const string Theorem = "A preference over lotteries satisfying the vNM axioms is expected-utility maximization.";

    /// <summary>Prospect theory and the Allais/Ellsberg paradoxes are behavioral counterexamples.</summary>
    public const string ProspectTheory = "Expected utility fails descriptively (Allais and Ellsberg paradoxes).";
}

/// <summary>The Allais paradox: the observed preference pattern no expected-utility function can satisfy.</summary>
public static class AllaisParadox
{
    /// <summary>Whether a utility function prefers the certainty of 1M over gamble B.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <returns>True when A is preferred to B.</returns>
    public static bool PrefersCertaintyAboveGamble(double utilityOneMillion, double utilityFiveMillion) =>
        utilityOneMillion > (0.89 * utilityOneMillion) + (0.10 * utilityFiveMillion);

    /// <summary>Whether a utility function prefers the 10% five-million gamble over the 11% one-million gamble.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <returns>True when D is preferred to C.</returns>
    public static bool PrefersTenPercentFiveMillion(double utilityOneMillion, double utilityFiveMillion) =>
        (0.10 * utilityFiveMillion) > (0.11 * utilityOneMillion);
}

/// <summary>The Ellsberg paradox: ambiguity aversion cannot be represented by one probability.</summary>
public static class EllsbergParadox
{
    /// <summary>
    /// Whether one red probability in the unknown urn makes both bets on the known 50/50 urn preferred.
    /// </summary>
    /// <param name="unknownUrnRedProbability">The assumed probability of red in the unknown urn.</param>
    /// <returns>True only at 0.5, so no non-degenerate probability reproduces the ambiguity-averse choices.</returns>
    public static bool KnownUrnPreferredForBothColours(double unknownUrnRedProbability) =>
        unknownUrnRedProbability <= 0.5 && 1.0 - unknownUrnRedProbability <= 0.5;
}

/// <summary>Criteria under no-probability uncertainty: maximin and minimax regret.</summary>
public static class UncertaintyDecision
{
    /// <summary>The max-min payoff across states of nature.</summary>
    /// <param name="payoffs">One row per action, one column per state.</param>
    /// <returns>The best worst-case payoff.</returns>
    public static double Maximin(double[][] payoffs)
    {
        ArgumentNullException.ThrowIfNull(payoffs);
        if (payoffs.Length == 0 || payoffs[0].Length == 0)
        {
            throw new ArgumentException("The payoff matrix must be nonempty.", nameof(payoffs));
        }

        return payoffs.Max(row => row.Min());
    }

    /// <summary>The minimized maximum regret.</summary>
    /// <param name="payoffs">One row per action, one column per state.</param>
    /// <returns>The minimax regret value.</returns>
    public static double MinimaxRegret(double[][] payoffs)
    {
        ArgumentNullException.ThrowIfNull(payoffs);
        if (payoffs.Length == 0 || payoffs[0].Length == 0)
        {
            throw new ArgumentException("The payoff matrix must be nonempty.", nameof(payoffs));
        }

        var states = payoffs[0].Length;
        var bestPerState = new double[states];
        for (var state = 0; state < states; state++)
        {
            bestPerState[state] = payoffs.Max(row => row[state]);
        }

        return payoffs.Min(row =>
        {
            var regret = 0.0;
            for (var state = 0; state < states; state++)
            {
                regret = Math.Max(regret, bestPerState[state] - row[state]);
            }

            return regret;
        });
    }
}
