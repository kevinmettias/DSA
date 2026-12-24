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

    // The utility of an outcome is the chance of the best one that makes a gamble between the best and the worst exactly as good
    // as the outcome. By continuity there is such a chance, by independence a larger one is better, and by independence again a
    // lottery is as good as the gamble that replaces each of its outcomes, whose chance of the best is the expected utility.
    /// <summary>Finds the utilities behind a preference, by asking which gambles are as good as each outcome.</summary>
    /// <param name="prefers">Whether the first lottery is at least as good as the second.</param>
    /// <param name="outcomes">The number of outcomes.</param>
    /// <param name="largestDenominator">The largest denominator that a utility may have.</param>
    /// <returns>The utility of each outcome, 0 for the worst and 1 for the best; all are 0 when all outcomes are as good.</returns>
    /// <exception cref="ArgumentException">
    /// No gamble with such a chance is as good as some outcome. Then the utility is another number, or the preference breaks
    /// one of the axioms and has none.
    /// </exception>
    public static Rational[] UtilitiesOf(
        Func<IReadOnlyList<Rational>, IReadOnlyList<Rational>, bool> prefers, int outcomes, long largestDenominator)
    {
        ArgumentNullException.ThrowIfNull(prefers);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(outcomes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(largestDenominator);
        Rational[][] sure = [.. Enumerable.Range(0, outcomes).Select(own => Enumerable.Range(0, outcomes).Select(other => (Rational)(own == other ? 1 : 0)).ToArray())];
        var best = sure.Aggregate((held, next) => prefers(held, next) ? held : next);
        var worst = sure.Aggregate((held, next) => prefers(next, held) ? held : next);

        return prefers(worst, best) ? new Rational[outcomes] : [.. sure.Select(UtilityOf)];

        // Every fraction is found once between its two neighbors below and above by adding numerators and denominators.
        Rational UtilityOf(Rational[] outcome)
        {
            if (prefers(outcome, best))
            {
                return Rational.One;
            }

            if (prefers(worst, outcome))
            {
                return Rational.Identity;
            }

            var (below, above) = (Rational.Identity, Rational.One);

            while (true)
            {
                var middle = new Rational(below.Numerator + above.Numerator, below.Denominator + above.Denominator);

                if (middle.Denominator > largestDenominator)
                {
                    throw new ArgumentException("No gamble between the best and the worst outcome is as good as some outcome.", nameof(prefers));
                }

                var gamble = Mix(best, worst, middle);
                var (isAtLeast, isAtMost) = (prefers(gamble, outcome), prefers(outcome, gamble));

                if (isAtLeast && isAtMost)
                {
                    return middle;
                }

                (below, above) = isAtLeast ? (below, middle) : (middle, above);
            }
        }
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
