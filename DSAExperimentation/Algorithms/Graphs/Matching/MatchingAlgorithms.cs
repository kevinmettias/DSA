using DSAExperimentation.DataStructures.Capabilities.Matching;

namespace DSAExperimentation.Algorithms.Graphs.Matching;

// Bipartite maximum matching (Kuhn augmenting paths and Hopcroft-Karp layers), weighted square
// assignment (Hungarian potentials), and stable marriage (Gale-Shapley with its stability law).
/// <summary>Bipartite maximum matching by Kuhn augmenting paths.</summary>
public readonly struct KuhnMatching : IMatching
{
    /// <inheritdoc/>
    public int[] MaximumMatching(int leftCount, int rightCount, IReadOnlyList<(int Left, int Right)> edges)
    {
        var paths = new AlternatingPaths(BuildAdjacency(leftCount, rightCount, edges), rightCount);

        for (var left = 0; left < leftCount; left++)
        {
            // What a search in vain has looked at leads nowhere until the matching changes.
            if (paths.TryAugment(left))
            {
                paths.Forget();
            }
        }

        return paths.LeftMatch;
    }

    internal static List<int>[] BuildAdjacency(
        int leftCount,
        int rightCount,
        IReadOnlyList<(int Left, int Right)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var adjacency = new List<int>[leftCount];

        for (var index = 0; index < leftCount; index++)
        {
            adjacency[index] = [];
        }

        foreach (var (left, right) in edges)
        {
            if (left < 0 || left >= leftCount || right < 0 || right >= rightCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            adjacency[left].Add(right);
        }

        return adjacency;
    }
}

// Every phase takes shortest paths that share no vertex until none is left, and the shortest path is longer after it. So
// there are at most about 2√V phases, and each looks at every edge a few times.
/// <summary>Bipartite maximum matching by Hopcroft-Karp breadth-first layers and DFS.</summary>
public readonly struct HopcroftKarpMatching : IMatching
{
    /// <inheritdoc/>
    public int[] MaximumMatching(int leftCount, int rightCount, IReadOnlyList<(int Left, int Right)> edges)
    {
        var adjacency = KuhnMatching.BuildAdjacency(leftCount, rightCount, edges);
        var paths = new AlternatingPaths(adjacency, rightCount);

        while (Layers(adjacency, paths) is { } layers)
        {
            paths.Forget();

            for (var left = 0; left < leftCount; left++)
            {
                if (paths.LeftMatch[left] < 0)
                {
                    paths.TryAugment(left, layers);
                }
            }
        }

        return paths.LeftMatch;
    }

    // How many matched edges lie between each left vertex and the nearest free one, up to the first layer with a free right
    // vertex beside it, and -1 beyond it; or null when no layer has one, since the matching is then a largest one.
    private static int[]? Layers(List<int>[] adjacency, AlternatingPaths paths)
    {
        var layers = new int[adjacency.Length];
        Array.Fill(layers, -1);
        var layer = Enumerable.Range(0, adjacency.Length).Where(left => paths.LeftMatch[left] < 0).ToList();

        for (var depth = 0; layer.Count > 0; depth++)
        {
            foreach (var left in layer)
            {
                layers[left] = depth;
            }

            var reached = layer.SelectMany(left => adjacency[left]).Select(right => paths.RightMatch[right]).ToList();

            if (reached.Contains(-1))
            {
                return layers;
            }

            layer = reached.Where(left => layers[left] < 0).Distinct().ToList();
        }

        return null;
    }
}

/// <summary>Weighted bipartite assignment by the Hungarian algorithm.</summary>
public static class HungarianAssignment
{
    /// <summary>Finds a minimum-cost assignment of rows to columns.</summary>
    /// <param name="cost">The square nonnegative cost matrix.</param>
    /// <returns>The assigned column per row.</returns>
    public static int[] Solve(int[][] cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        var size = cost.Length;

        if (size == 0 || cost.Any(row => row.Length != size))
        {
            throw new ArgumentException("The assignment cost matrix must be square and nonempty.", nameof(cost));
        }

        var potentialsRow = new long[size + 1];
        var potentialsColumn = new long[size + 1];
        var columnMatch = new int[size + 1];
        var previous = new int[size + 1];

        for (var row = 1; row <= size; row++)
        {
            columnMatch[0] = row;
            var minimum = new long[size + 1];
            Array.Fill(minimum, long.MaxValue);
            var used = new bool[size + 1];
            var column = 0;

            do
            {
                used[column] = true;
                var currentRow = columnMatch[column];
                var delta = long.MaxValue;
                var nextColumn = 0;

                for (var candidate = 1; candidate <= size; candidate++)
                {
                    if (used[candidate])
                    {
                        continue;
                    }

                    var reduced = cost[currentRow - 1][candidate - 1]
                        - potentialsRow[currentRow]
                        - potentialsColumn[candidate];

                    if (reduced < minimum[candidate])
                    {
                        minimum[candidate] = reduced;
                        previous[candidate] = column;
                    }

                    if (minimum[candidate] < delta)
                    {
                        delta = minimum[candidate];
                        nextColumn = candidate;
                    }
                }

                for (var index = 0; index <= size; index++)
                {
                    if (used[index])
                    {
                        potentialsRow[columnMatch[index]] += delta;
                        potentialsColumn[index] -= delta;
                    }
                    else if (index > 0)
                    {
                        minimum[index] -= delta;
                    }
                }

                column = nextColumn;
            }
            while (columnMatch[column] != 0);

            do
            {
                var previousColumn = previous[column];
                columnMatch[column] = columnMatch[previousColumn];
                column = previousColumn;
            }
            while (column != 0);
        }

        var assignment = new int[size];

        for (var column = 1; column <= size; column++)
        {
            if (columnMatch[column] > 0)
            {
                assignment[columnMatch[column] - 1] = column - 1;
            }
        }

        return assignment;
    }
}

/// <summary>Stable marriage by Gale-Shapley with the blocking-pair stability law.</summary>
public static class StableMarriage
{
    /// <summary>Computes a stable matching from complete strict preference lists.</summary>
    /// <param name="menPreferences">Each man's women in preference order.</param>
    /// <param name="womenPreferences">Each woman's men in preference order.</param>
    /// <returns>The matched woman per man.</returns>
    public static int[] Match(int[][] menPreferences, int[][] womenPreferences)
    {
        ArgumentNullException.ThrowIfNull(menPreferences);
        ArgumentNullException.ThrowIfNull(womenPreferences);
        var count = menPreferences.Length;
        var womenRank = new int[count, count];

        for (var woman = 0; woman < count; woman++)
        {
            for (var rank = 0; rank < womenPreferences[woman].Length; rank++)
            {
                womenRank[woman, womenPreferences[woman][rank]] = rank;
            }
        }

        var nextProposal = new int[count];
        var womanPartner = new int[count];
        var manPartner = new int[count];
        Array.Fill(womanPartner, -1);
        Array.Fill(manPartner, -1);
        var free = new Queue<int>();

        for (var man = 0; man < count; man++)
        {
            free.Enqueue(man);
        }

        while (free.Count > 0)
        {
            var man = free.Dequeue();
            var woman = menPreferences[man][nextProposal[man]++];

            if (womanPartner[woman] < 0)
            {
                womanPartner[woman] = man;
                manPartner[man] = woman;
            }
            else if (womenRank[woman, man] < womenRank[woman, womanPartner[woman]])
            {
                var old = womanPartner[woman];
                manPartner[old] = -1;
                free.Enqueue(old);
                womanPartner[woman] = man;
                manPartner[man] = woman;
            }
            else
            {
                free.Enqueue(man);
            }
        }

        return manPartner;
    }

    /// <summary>Checks that no unmatched man-woman pair blocks the matching.</summary>
    /// <param name="menPreferences">Each man's women in preference order.</param>
    /// <param name="womenPreferences">Each woman's men in preference order.</param>
    /// <param name="manPartner">The matched woman per man.</param>
    /// <returns>True when no blocking pair exists.</returns>
    public static bool IsStable(int[][] menPreferences, int[][] womenPreferences, int[] manPartner)
    {
        var count = menPreferences.Length;

        if (manPartner.Length != count)
        {
            return false;
        }

        var manRank = new int[count, count];

        for (var man = 0; man < count; man++)
        {
            for (var rank = 0; rank < menPreferences[man].Length; rank++)
            {
                manRank[man, menPreferences[man][rank]] = rank;
            }
        }

        var womanPartner = new int[count];
        Array.Fill(womanPartner, -1);

        for (var man = 0; man < count; man++)
        {
            var woman = manPartner[man];

            if (woman < 0 || woman >= count || womanPartner[woman] >= 0)
            {
                return false;
            }

            womanPartner[woman] = man;
        }

        var womenRank = new int[count, count];

        for (var woman = 0; woman < count; woman++)
        {
            for (var rank = 0; rank < womenPreferences[woman].Length; rank++)
            {
                womenRank[woman, womenPreferences[woman][rank]] = rank;
            }
        }

        for (var man = 0; man < count; man++)
        {
            for (var woman = 0; woman < count; woman++)
            {
                if (woman == manPartner[man])
                {
                    continue;
                }

                if (manRank[man, woman] < manRank[man, manPartner[man]]
                    && womenRank[woman, man] < womenRank[woman, womanPartner[woman]])
                {
                    return false;
                }
            }
        }

        return true;
    }
}
