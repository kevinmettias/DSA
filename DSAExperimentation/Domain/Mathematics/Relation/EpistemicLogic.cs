namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite S5 epistemic models: knowledge and common knowledge.</summary>
public static class EpistemicLogic
{
    /// <summary>Checks that an accessibility relation is an equivalence relation (S5).</summary>
    /// <param name="accessibility">The square accessibility matrix.</param>
    /// <returns>True when reflexive, symmetric and transitive.</returns>
    public static bool IsS5(bool[][] accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        var count = accessibility.Length;
        if (count == 0 || accessibility.Any(row => row.Length != count))
        {
            throw new ArgumentException("Accessibility must be a nonempty square matrix.", nameof(accessibility));
        }

        for (var first = 0; first < count; first++)
        {
            if (!accessibility[first][first])
            {
                return false;
            }

            for (var second = 0; second < count; second++)
            {
                if (accessibility[first][second] != accessibility[second][first])
                {
                    return false;
                }

                if (!accessibility[first][second])
                {
                    continue;
                }

                for (var third = 0; third < count; third++)
                {
                    if (accessibility[second][third] && !accessibility[first][third])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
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

        var visited = new bool[proposition.Count];
        var queue = new Queue<int>();
        visited[world] = true;
        queue.Enqueue(world);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!proposition[current])
            {
                return false;
            }

            for (var next = 0; next < proposition.Count; next++)
            {
                if (accessibility[current][next] && !visited[next])
                {
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        return true;
    }
}
