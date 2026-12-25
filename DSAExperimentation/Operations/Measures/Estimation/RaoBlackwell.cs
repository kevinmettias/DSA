using DSAExperimentation.Relations.Orders.Preferences;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Operations.Measures.Estimation;

// A statistic is sufficient when the chance of an outcome, once the statistic is known, is the same for every member of the
// family. The mean of an estimate given the statistic is then an estimate itself, as it needs no knowledge of the member. It is
// right on average where the first one was, and its variance is smaller by what the first one varied while the statistic stood
// still. A statistic is complete when only 0 has mean 0 under every member. Then no two estimates by the statistic have the same
// means, so the one found is the best there is, by the theorem of Lehmann and Scheffé.
/// <summary>Estimates improved by what a sufficient statistic keeps, for a finite family of laws on the same outcomes.</summary>
public static class RaoBlackwell
{
    /// <summary>Decides whether a statistic keeps all that the outcome tells about the member of the family.</summary>
    /// <typeparam name="TValue">The type of the statistic.</typeparam>
    /// <param name="family">For each member, the chance of each outcome.</param>
    /// <param name="statistic">The value of the statistic at each outcome.</param>
    /// <returns>True when the chances of the outcomes with one value stand in the same ratio under all members.</returns>
    public static bool IsSufficient<TValue>(IReadOnlyList<IReadOnlyList<Rational>> family, IReadOnlyList<TValue> statistic)
    {
        RequireFamily(family, statistic);

        return ClassesOf(statistic).All(alike => ChancesWithin(family, alike).Distinct(LawComparer.Instance).Count() <= 1);
    }

    /// <summary>Decides whether two different functions of a statistic always differ in their mean under some member.</summary>
    /// <typeparam name="TValue">The type of the statistic.</typeparam>
    /// <param name="family">For each member, the chance of each outcome.</param>
    /// <param name="statistic">The value of the statistic at each outcome.</param>
    /// <returns>True when no function of the statistic but 0 has mean 0 under every member; values without a chance do not count.</returns>
    public static bool IsComplete<TValue>(IReadOnlyList<IReadOnlyList<Rational>> family, IReadOnlyList<TValue> statistic)
    {
        RequireFamily(family, statistic);
        int[][] seen = [.. ClassesOf(statistic).Where(alike => alike.Any(outcome => family.Any(law => law[outcome].Sign > 0)))];

        return FieldElimination<Rational, Rational>.Rank([.. family.Select(law => seen.Select(alike => Chance(law, alike)).ToArray())]) == seen.Length;
    }

    /// <summary>The mean of an estimate given a sufficient statistic.</summary>
    /// <typeparam name="TValue">The type of the statistic.</typeparam>
    /// <param name="family">For each member, the chance of each outcome.</param>
    /// <param name="statistic">The value of the statistic at each outcome.</param>
    /// <param name="estimate">The estimate at each outcome.</param>
    /// <returns>The new estimate at each outcome, the same wherever the statistic is, and 0 where no member has a chance.</returns>
    /// <exception cref="ArgumentException">The statistic is not sufficient, so the mean would depend on the member.</exception>
    public static Rational[] Improve<TValue>(
        IReadOnlyList<IReadOnlyList<Rational>> family, IReadOnlyList<TValue> statistic, IReadOnlyList<Rational> estimate)
    {
        ArgumentNullException.ThrowIfNull(estimate);

        if (!IsSufficient(family, statistic))
        {
            throw new ArgumentException("The statistic is not sufficient.", nameof(statistic));
        }

        if (estimate.Count != statistic.Count)
        {
            throw new ArgumentException("Each outcome needs an estimate.", nameof(estimate));
        }

        var improved = new Rational[estimate.Count];

        foreach (var alike in ClassesOf(statistic))
        {
            var chances = ChancesWithin(family, alike).FirstOrDefault() ?? new Rational[alike.Length];
            var mean = FiniteLaw.Sum(chances.Zip(alike, (chance, outcome) => chance * estimate[outcome]));

            foreach (var outcome in alike)
            {
                improved[outcome] = mean;
            }
        }

        return improved;
    }

    /// <summary>The mean and the variance of an estimate under one law.</summary>
    /// <param name="law">The chance of each outcome.</param>
    /// <param name="estimate">The estimate at each outcome.</param>
    /// <returns>Both numbers.</returns>
    public static (Rational Mean, Rational Variance) Moments(IReadOnlyList<Rational> law, IReadOnlyList<Rational> estimate)
    {
        FiniteLaw.Require(law, nameof(law));
        var mean = ExpectedUtility.Value(estimate, law);

        return (mean, ExpectedUtility.Value([.. estimate.Select(value => (value - mean) * (value - mean))], law));
    }

    private static int[][] ClassesOf<TValue>(IReadOnlyList<TValue> statistic) =>
        [.. Enumerable.Range(0, statistic.Count).GroupBy(outcome => statistic[outcome]).Select(group => group.ToArray())];

    private static Rational Chance(IReadOnlyList<Rational> law, int[] outcomes) => FiniteLaw.Sum(outcomes.Select(outcome => law[outcome]));

    // The members under which none of the outcomes has a chance say nothing.
    private static IEnumerable<Rational[]> ChancesWithin(IReadOnlyList<IReadOnlyList<Rational>> family, int[] alike) =>
        from law in family
        let whole = Chance(law, alike)
        where whole.Sign > 0
        select alike.Select(outcome => law[outcome] / whole).ToArray();

    private static void RequireFamily<TValue>(IReadOnlyList<IReadOnlyList<Rational>> family, IReadOnlyList<TValue> statistic)
    {
        ArgumentNullException.ThrowIfNull(family);
        ArgumentNullException.ThrowIfNull(statistic);

        foreach (var law in family)
        {
            FiniteLaw.Require(law, nameof(family));
        }

        if (family.Count == 0 || family.Any(law => law.Count != statistic.Count))
        {
            throw new ArgumentException("There must be a member, and each gives a chance to every outcome.", nameof(family));
        }
    }

    private sealed class LawComparer : IEqualityComparer<Rational[]>
    {
        public static readonly LawComparer Instance = new();

        public bool Equals(Rational[]? x, Rational[]? y) => x is null ? y is null : y is not null && x.SequenceEqual(y);

        public int GetHashCode(Rational[] obj) => obj.Length == 0 ? 0 : obj[0].GetHashCode();
    }
}
