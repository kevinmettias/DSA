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
