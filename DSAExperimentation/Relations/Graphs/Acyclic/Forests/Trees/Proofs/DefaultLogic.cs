using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>A finite default-logic rule: prerequisite, blocking condition and conclusion.</summary>
/// <param name="Prerequisite">The required fact.</param>
/// <param name="BlockedBy">The fact whose presence blocks the default.</param>
/// <param name="Conclusion">The concluded fact.</param>
public sealed record DefaultRule(string Prerequisite, string BlockedBy, string Conclusion);

// Reiter, "A logic for default reasoning", Artificial Intelligence 13 (1980): an extension is a set of facts that the
// initial ones generate through exactly the rules it does not block. Whether a rule may fire depends on the finished set,
// so the search guesses which blocking facts end up in it and keeps a guess the resulting closure bears out.
/// <summary>Finite default-logic extensions.</summary>
public static class DefaultLogic
{
    /// <summary>
    /// Finds an extension: a set that equals the facts closed under the rules the set does not block. Where rules block
    /// each other the earliest rules win. The time is exponential in the number of distinct blocking facts.
    /// </summary>
    /// <param name="facts">The initial facts.</param>
    /// <param name="defaults">The default rules.</param>
    /// <returns>The extension facts, or null when the theory has no extension.</returns>
    public static IReadOnlySet<string>? Extension(
        IEnumerable<string> facts, IReadOnlyList<DefaultRule> defaults)
    {
        ArgumentNullException.ThrowIfNull(facts);
        ArgumentNullException.ThrowIfNull(defaults);
        string[] blockers = [.. defaults.Select(rule => rule.BlockedBy).Distinct(StringComparer.Ordinal)];

        return Search([.. facts], defaults, blockers, [], []);
    }

    private static HashSet<string>? Search(
        string[] facts, IReadOnlyList<DefaultRule> defaults, string[] undecided, HashSet<string> absent, HashSet<string> present)
    {
        // Undecided blockers count as present for the least the guess can derive, and as absent for the most.
        var least = Closure(facts, defaults.Where(rule => absent.Contains(rule.BlockedBy)));
        var most = Closure(facts, defaults.Where(rule => !present.Contains(rule.BlockedBy)));
        if (least.Overlaps(absent) || !present.IsSubsetOf(most))
        {
            return null;
        }

        return undecided is [var blocker, .. var rest]
            ? Search(facts, defaults, rest, [.. absent, blocker], present) ?? Search(facts, defaults, rest, absent, [.. present, blocker])
            : least;
    }

    private static HashSet<string> Closure(string[] facts, IEnumerable<DefaultRule> rules)
    {
        var closure = new HashSet<string>(facts, StringComparer.Ordinal);
        DefaultRule[] unblocked = [.. rules];
        var grew = true;
        while (grew)
        {
            grew = false;
            foreach (var rule in unblocked)
            {
                grew |= closure.Contains(rule.Prerequisite) && closure.Add(rule.Conclusion);
            }
        }

        return closure;
    }
}
