using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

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
        RequireSameOutcomes(utilities, probabilities);

        return utilities.Zip(probabilities, (utility, probability) => utility * probability).Sum();
    }

    /// <summary>The exact expected utility sum of utilities times probabilities.</summary>
    /// <param name="utilities">The outcome utilities.</param>
    /// <param name="probabilities">The outcome probabilities summing to one.</param>
    /// <returns>The expected utility.</returns>
    public static Rational Value(IReadOnlyList<Rational> utilities, IReadOnlyList<Rational> probabilities)
    {
        RequireSameOutcomes(utilities, probabilities);

        return utilities.Zip(probabilities, Rational.Multiply).Aggregate(Rational.Identity, Rational.Combine);
    }

    // Independence is the axiom that separates expected utility from other rankings of lotteries: mixing the same third
    // lottery into both sides, at the same chance, may not change which side is preferred. Two lotteries that are equally
    // good must stay so, which rounding of the mixtures would undo, so the probabilities are fractions.
    /// <summary>Checks the independence axiom of a preference on every triple of the listed lotteries.</summary>
    /// <param name="prefers">Whether the first lottery is at least as good as the second.</param>
    /// <param name="lotteries">Lotteries over the same outcomes, each a list of probabilities.</param>
    /// <param name="weight">The chance, strictly between zero and one, of the lottery that is compared.</param>
    /// <returns>True when no mixture reverses a preference.</returns>
    public static bool SatisfiesIndependence(
        Func<IReadOnlyList<Rational>, IReadOnlyList<Rational>, bool> prefers,
        IReadOnlyList<IReadOnlyList<Rational>> lotteries,
        Rational weight)
    {
        ArgumentNullException.ThrowIfNull(prefers);
        ArgumentNullException.ThrowIfNull(lotteries);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(weight, Rational.Identity);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(weight, Rational.One);

        return lotteries.All(first => lotteries.All(second => lotteries.All(third =>
            prefers(first, second) == prefers(Mix(first, third, weight), Mix(second, third, weight)))));
    }

    private static Rational[] Mix(IReadOnlyList<Rational> lottery, IReadOnlyList<Rational> other, Rational weight)
    {
        if (lottery.Count != other.Count)
        {
            throw new ArgumentException("The lotteries must share their outcomes.", nameof(other));
        }

        return [.. lottery.Zip(other, (left, right) => (weight * left) + ((Rational.One - weight) * right))];
    }

    private static void RequireSameOutcomes<TNumber>(IReadOnlyList<TNumber> utilities, IReadOnlyList<TNumber> probabilities)
    {
        ArgumentNullException.ThrowIfNull(utilities);
        ArgumentNullException.ThrowIfNull(probabilities);
        if (utilities.Count != probabilities.Count || utilities.Count == 0)
        {
            throw new ArgumentException("Utilities and probabilities must be nonempty and equally sized.");
        }
    }
}
