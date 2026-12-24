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

    // Independence is the axiom that separates expected utility from other rankings of lotteries: mixing the same third
    // lottery into both sides, at the same chance, may not change which side is preferred.
    /// <summary>Checks the independence axiom of a preference on every triple of the listed lotteries.</summary>
    /// <param name="prefers">Whether the first lottery is at least as good as the second.</param>
    /// <param name="lotteries">Lotteries over the same outcomes, each a list of probabilities.</param>
    /// <param name="weight">The chance, strictly between zero and one, of the lottery that is compared.</param>
    /// <returns>True when no mixture reverses a preference.</returns>
    public static bool SatisfiesIndependence(
        Func<IReadOnlyList<double>, IReadOnlyList<double>, bool> prefers,
        IReadOnlyList<IReadOnlyList<double>> lotteries,
        double weight)
    {
        ArgumentNullException.ThrowIfNull(prefers);
        ArgumentNullException.ThrowIfNull(lotteries);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(weight, 1.0);

        return lotteries.All(first => lotteries.All(second => lotteries.All(third =>
            prefers(first, second) == prefers(Mix(first, third, weight), Mix(second, third, weight)))));
    }

    private static double[] Mix(IReadOnlyList<double> lottery, IReadOnlyList<double> other, double weight)
    {
        if (lottery.Count != other.Count)
        {
            throw new ArgumentException("The lotteries must share their outcomes.", nameof(other));
        }

        return [.. lottery.Zip(other, (left, right) => (weight * left) + ((1 - weight) * right))];
    }
}
