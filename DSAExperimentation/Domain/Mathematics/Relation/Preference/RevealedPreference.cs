namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Revealed preference consistency (WARP).</summary>
public static class RevealedPreference
{
    /// <summary>Observed choice of one element from a budget set.</summary>
    /// <param name="Budget">The available alternatives.</param>
    /// <param name="Choice">The selected alternative.</param>
    public readonly record struct Observation(IReadOnlySet<int> Budget, int Choice);

    /// <summary>Checks the weak axiom of revealed preference over observations.</summary>
    /// <param name="observations">The observed budget/choice pairs.</param>
    /// <returns>True when no pair violates WARP.</returns>
    public static bool SatisfiesWarp(IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);

        for (var first = 0; first < observations.Count; first++)
        {
            for (var second = first + 1; second < observations.Count; second++)
            {
                var left = observations[first];
                var right = observations[second];

                if (left.Budget.Contains(right.Choice) && right.Budget.Contains(left.Choice)
                    && left.Choice != right.Choice)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks the strong axiom of revealed preference: the revealed relation has no cycle.</summary>
    /// <param name="observations">The observed budget/choice pairs.</param>
    /// <returns>True when the direct revealed-preference relation is acyclic.</returns>
    public static bool SatisfiesSarp(IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var edges = new Dictionary<int, HashSet<int>>();

        foreach (var observation in observations)
        {
            if (!edges.TryGetValue(observation.Choice, out var targets))
            {
                targets = [];
                edges[observation.Choice] = targets;
            }

            foreach (var alternative in observation.Budget)
            {
                if (alternative != observation.Choice)
                {
                    targets.Add(alternative);
                }
            }
        }

        foreach (var start in edges.Keys)
        {
            var visited = new HashSet<int>();
            if (ReachesCycle(edges, start, start, visited))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ReachesCycle(Dictionary<int, HashSet<int>> edges, int current, int target, HashSet<int> visited)
    {
        if (!edges.TryGetValue(current, out var targets))
        {
            return false;
        }

        foreach (var next in targets)
        {
            if (next == target)
            {
                return true;
            }

            if (visited.Add(next) && ReachesCycle(edges, next, target, visited))
            {
                return true;
            }
        }

        return false;
    }
}
