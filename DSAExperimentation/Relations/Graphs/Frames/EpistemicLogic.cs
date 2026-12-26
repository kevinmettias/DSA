using DSAExperimentation.Relations.Graphs.Reachability;

namespace DSAExperimentation.Relations.Graphs.Frames;

/// <summary>Finite S5 epistemic models: knowledge and common knowledge.</summary>
public static class EpistemicLogic
{
    /// <summary>Checks that an accessibility relation is an equivalence relation (S5).</summary>
    /// <param name="accessibility">The square accessibility matrix.</param>
    /// <returns>True when reflexive, symmetric and transitive.</returns>
    public static bool IsS5(bool[][] accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);

        return accessibility.Length > 0
            ? RelationLaws.IsEquivalence(new JaggedWeights<bool>(accessibility, accessibility.Length))
            : throw new ArgumentException("Accessibility must be a nonempty square matrix.", nameof(accessibility));
    }

    /// <summary>Evaluates knowledge of a proposition at a world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="proposition">The valuation of the proposition at each world.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the proposition holds at every accessible world.</returns>
    public static bool Knows(bool[][] accessibility, IReadOnlyList<bool> proposition, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(proposition);
        if (accessibility.Length != proposition.Count || world < 0 || world >= proposition.Count)
        {
            throw new ArgumentException("Accessibility, valuation and world must agree.");
        }

        for (var other = 0; other < proposition.Count; other++)
        {
            if (accessibility[world][other] && !proposition[other])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Evaluates common knowledge of a proposition at a world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="proposition">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the proposition holds throughout the reachable component.</returns>
    public static bool CommonKnowledge(bool[][] accessibility, IReadOnlyList<bool> proposition, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(proposition);
        if (accessibility.Length != proposition.Count || world < 0 || world >= proposition.Count)
        {
            throw new ArgumentException("Accessibility, valuation and world must agree.");
        }

        return !ReachableVertices<int>.TryFind(
            [world],
            current => Enumerable.Range(0, proposition.Count).Where(next => accessibility[current][next]),
            reached => !proposition[reached],
            out _);
    }
}
