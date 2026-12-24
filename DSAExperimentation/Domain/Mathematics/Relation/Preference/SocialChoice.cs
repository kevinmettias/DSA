namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Social choice facts: majority preference and the Condorcet cycle behind Arrow's theorem.</summary>
public static class SocialChoice
{
    /// <summary>Builds the pairwise majority relation over alternatives.</summary>
    /// <param name="voters">Each voter's ranking from most to least preferred, every alternative once.</param>
    /// <param name="alternativeCount">The number of alternatives.</param>
    /// <returns>Beats[a, b] is true when a is majority-preferred to b.</returns>
    /// <exception cref="ArgumentException">A ballot leaves out an alternative, repeats one or names one there is not.</exception>
    public static bool[,] MajorityRelation(IReadOnlyList<int[]> voters, int alternativeCount)
    {
        ArgumentNullException.ThrowIfNull(voters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(alternativeCount);

        if (voters.Any(ranking => !ranking.Order().SequenceEqual(Enumerable.Range(0, alternativeCount))))
        {
            throw new ArgumentException("Every ballot must rank each alternative exactly once.", nameof(voters));
        }

        var beats = new bool[alternativeCount, alternativeCount];

        for (var first = 0; first < alternativeCount; first++)
        {
            for (var second = 0; second < alternativeCount; second++)
            {
                if (first == second)
                {
                    continue;
                }

                var votes = 0;
                foreach (var ranking in voters)
                {
                    if (Array.IndexOf(ranking, first) < Array.IndexOf(ranking, second))
                    {
                        votes++;
                    }
                }

                beats[first, second] = votes > voters.Count / 2;
            }
        }

        return beats;
    }

    /// <summary>Whether the majority relation has a directed cycle.</summary>
    /// <param name="relation">The majority relation.</param>
    /// <returns>True when at least one cycle exists.</returns>
    public static bool HasCycle(bool[,] relation)
    {
        ArgumentNullException.ThrowIfNull(relation);
        var count = relation.GetLength(0);

        for (var start = 0; start < count; start++)
        {
            var visited = new bool[count];
            visited[start] = true;
            if (Reaches(relation, start, start, visited))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reaches(bool[,] relation, int current, int target, bool[] visited)
    {
        for (var next = 0; next < relation.GetLength(0); next++)
        {
            if (!relation[current, next])
            {
                continue;
            }

            if (next == target)
            {
                return true;
            }

            if (visited[next])
            {
                continue;
            }

            visited[next] = true;
            if (Reaches(relation, next, target, visited))
            {
                return true;
            }
        }

        return false;
    }
}
