using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>AGM belief revision over finite worlds with a plausibility ranking.</summary>
public static class AgmBeliefRevision
{
    // Darwiche and Pearl's concrete operator ("On the logic of iterated belief revision", Artificial Intelligence 89,
    // 1997, section 4). Removing the other worlds instead would leave nothing to believe when later evidence contradicts
    // this one.
    /// <summary>
    /// Revises a finite plausibility ranking by evidence: the most plausible evidence worlds move to rank 0, the others
    /// one rank away from the evidence, and each group keeps its relative ranks.
    /// </summary>
    /// <param name="plausibilityRanks">The rank of each world, lower being more plausible.</param>
    /// <param name="evidence">Whether each world satisfies the new evidence.</param>
    /// <returns>The revised ranks, every world still ranked.</returns>
    public static int[] Revise(int[] plausibilityRanks, bool[] evidence)
    {
        ArgumentNullException.ThrowIfNull(plausibilityRanks);
        ArgumentNullException.ThrowIfNull(evidence);
        if (plausibilityRanks.Length != evidence.Length)
        {
            throw new ArgumentException("Ranks and evidence must have one entry per world.");
        }

        if (!evidence.Any(value => value))
        {
            throw new ArgumentException("Revision requires at least one world satisfying the evidence.", nameof(evidence));
        }

        var least = plausibilityRanks.Min();
        var leastEvidence = plausibilityRanks.Where((_, world) => evidence[world]).Min();
        return
        [
            .. plausibilityRanks.Select((rank, world) => checked(evidence[world] ? rank - leastEvidence : rank - least + 1)),
        ];
    }

    /// <summary>The belief set: worlds at the minimum plausibility rank.</summary>
    /// <param name="plausibilityRanks">The world ranks.</param>
    /// <returns>The most plausible world indices.</returns>
    public static int[] BeliefWorlds(int[] plausibilityRanks)
    {
        ArgumentNullException.ThrowIfNull(plausibilityRanks);
        var minimum = plausibilityRanks.Min();

        return [.. Enumerable.Range(0, plausibilityRanks.Length).Where(world => plausibilityRanks[world] == minimum)];
    }

    /// <summary>Whether the current belief set entails the given formula.</summary>
    /// <param name="plausibilityRanks">The world ranks.</param>
    /// <param name="formula">The formula truth value per world.</param>
    /// <returns>True when every most plausible world satisfies the formula.</returns>
    public static bool Entails(int[] plausibilityRanks, bool[] formula)
    {
        ArgumentNullException.ThrowIfNull(plausibilityRanks);
        ArgumentNullException.ThrowIfNull(formula);
        if (plausibilityRanks.Length != formula.Length)
        {
            throw new ArgumentException("Ranks and formula must have one entry per world.");
        }

        return BeliefWorlds(plausibilityRanks).All(world => formula[world]);
    }

    /// <summary>Lexicographic revision: all evidence worlds become more plausible than non-evidence worlds.</summary>
    /// <param name="plausibilityRanks">The world ranks.</param>
    /// <param name="evidence">Whether each world satisfies the new evidence.</param>
    /// <returns>The revised ranking with relative orders retained within each partition.</returns>
    public static int[] LexicographicRevise(int[] plausibilityRanks, bool[] evidence)
    {
        ArgumentNullException.ThrowIfNull(plausibilityRanks);
        ArgumentNullException.ThrowIfNull(evidence);
        if (plausibilityRanks.Length != evidence.Length)
        {
            throw new ArgumentException("Ranks and evidence must have one entry per world.");
        }

        if (!evidence.Any(value => value))
        {
            throw new ArgumentException("Revision requires at least one world satisfying the evidence.", nameof(evidence));
        }

        var evidenceOrder = Enumerable.Range(0, plausibilityRanks.Length)
            .Where(world => evidence[world])
            .Select(world => plausibilityRanks[world])
            .Distinct()
            .Order()
            .Select((rank, index) => (rank, index))
            .ToDictionary(pair => pair.rank, pair => pair.index);
        var otherOrder = Enumerable.Range(0, plausibilityRanks.Length)
            .Where(world => !evidence[world])
            .Select(world => plausibilityRanks[world])
            .Distinct()
            .Order()
            .Select((rank, index) => (rank, index))
            .ToDictionary(pair => pair.rank, pair => pair.index);
        var offset = evidenceOrder.Count;
        var revised = new int[plausibilityRanks.Length];
        for (var world = 0; world < plausibilityRanks.Length; world++)
        {
            revised[world] = evidence[world]
                ? evidenceOrder[plausibilityRanks[world]]
                : offset + otherOrder[plausibilityRanks[world]];
        }

        return revised;
    }

    /// <summary>Contracts the belief set by a formula using closest counterexamples in the ranking.</summary>
    /// <param name="plausibilityRanks">The world ranks.</param>
    /// <param name="formula">The contracted formula truth value per world.</param>
    /// <returns>The contracted ranking.</returns>
    public static int[] Contract(int[] plausibilityRanks, bool[] formula)
    {
        ArgumentNullException.ThrowIfNull(plausibilityRanks);
        ArgumentNullException.ThrowIfNull(formula);
        if (plausibilityRanks.Length != formula.Length)
        {
            throw new ArgumentException("Ranks and formula must have one entry per world.");
        }

        var contracted = (int[])plausibilityRanks.Clone();
        if (!Entails(plausibilityRanks, formula))
        {
            return contracted;
        }

        var counterexamples = Enumerable.Range(0, formula.Length).Where(world => !formula[world]).ToList();
        if (counterexamples.Count == 0)
        {
            return contracted;
        }

        var minimum = plausibilityRanks.Min();
        var closest = counterexamples.Min(world => plausibilityRanks[world]);
        foreach (var world in counterexamples.Where(world => plausibilityRanks[world] == closest))
        {
            contracted[world] = minimum;
        }

        return contracted;
    }
}

/// <summary>One-variable Presburger arithmetic: existential conjunctions of linear inequalities.</summary>
public static class PresburgerArithmetic
{
    /// <summary>Decides whether an integer x exists satisfying every a·x ≤ b inequality.</summary>
    /// <param name="inequalities">The (a, b) linear inequalities.</param>
    /// <returns>True when an integer solution exists.</returns>
    public static bool Satisfiable(IReadOnlyList<(long A, long B)> inequalities)
    {
        ArgumentNullException.ThrowIfNull(inequalities);
        var lower = long.MinValue / 4;
        var upper = long.MaxValue / 4;

        foreach (var (coefficient, bound) in inequalities)
        {
            if (coefficient == 0)
            {
                if (0 > bound)
                {
                    return false;
                }

                continue;
            }

            if (coefficient > 0)
            {
                upper = Math.Min(upper, FloorDivide(bound, coefficient));
            }
            else
            {
                lower = Math.Max(lower, CeilDivide(bound, coefficient));
            }
        }

        return lower <= upper;
    }

    private static long FloorDivide(long numerator, long denominator)
    {
        var quotient = numerator / denominator;
        var remainder = numerator % denominator;
        return remainder != 0 && ((remainder < 0) != (denominator < 0)) ? quotient - 1 : quotient;
    }

    private static long CeilDivide(long numerator, long denominator) =>
        -FloorDivide(-numerator, denominator);
}
