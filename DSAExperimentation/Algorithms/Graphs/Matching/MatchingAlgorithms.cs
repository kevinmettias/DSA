using DSAExperimentation.DataStructures.Capabilities.Matching;

namespace DSAExperimentation.Algorithms.Graphs.Matching;

// Bipartite maximum matching (Kuhn augmenting paths and Hopcroft-Karp layers), weighted square
// assignment (Hungarian potentials), exact general-graph maximum matching for small finite
// witnesses, and stable marriage (Gale-Shapley with its stability law).
/// <summary>Bipartite maximum matching by Kuhn augmenting paths.</summary>
public readonly struct KuhnMatching : IMatching
{
    /// <inheritdoc/>
    public int[] MaximumMatching(int leftCount, int rightCount, IReadOnlyList<(int Left, int Right)> edges)
    {
        var adjacency = BuildAdjacency(leftCount, rightCount, edges);
        var rightMatch = new int[rightCount];
        Array.Fill(rightMatch, -1);
        var leftMatch = new int[leftCount];
        Array.Fill(leftMatch, -1);

        for (var left = 0; left < leftCount; left++)
        {
            var visited = new bool[rightCount];
            TryAugment(left, adjacency, rightMatch, leftMatch, visited);
        }

        return leftMatch;
    }

    private static bool TryAugment(
        int left,
        List<int>[] adjacency,
        int[] rightMatch,
        int[] leftMatch,
        bool[] visited)
    {
        foreach (var right in adjacency[left])
        {
            if (visited[right])
            {
                continue;
            }

            visited[right] = true;

            if (rightMatch[right] < 0
                || TryAugment(rightMatch[right], adjacency, rightMatch, leftMatch, visited))
            {
                rightMatch[right] = left;
                leftMatch[left] = right;
                return true;
            }
        }

        return false;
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

/// <summary>Bipartite maximum matching by Hopcroft-Karp breadth-first layers and DFS.</summary>
public readonly struct HopcroftKarpMatching : IMatching
{
    /// <inheritdoc/>
    public int[] MaximumMatching(int leftCount, int rightCount, IReadOnlyList<(int Left, int Right)> edges)
    {
        var adjacency = KuhnMatching.BuildAdjacency(leftCount, rightCount, edges);
        var leftMatch = new int[leftCount];
        var rightMatch = new int[rightCount];
        Array.Fill(leftMatch, -1);
        Array.Fill(rightMatch, -1);

        while (true)
        {
            var distance = new int[leftCount];
            Array.Fill(distance, -1);
            var queue = new Queue<int>();

            for (var left = 0; left < leftCount; left++)
            {
                if (leftMatch[left] < 0)
                {
                    distance[left] = 0;
                    queue.Enqueue(left);
                }
            }

            var found = false;

            while (queue.Count > 0)
            {
                var left = queue.Dequeue();

                foreach (var right in adjacency[left])
                {
                    var next = rightMatch[right];

                    if (next < 0)
                    {
                        found = true;
                    }
                    else if (distance[next] < 0)
                    {
                        distance[next] = distance[left] + 1;
                        queue.Enqueue(next);
                    }
                }
            }

            if (!found)
            {
                break;
            }

            for (var left = 0; left < leftCount; left++)
            {
                if (leftMatch[left] < 0)
                {
                    var visited = new bool[rightCount];
                    TryLayeredAugment(left, adjacency, rightMatch, leftMatch, distance, visited);
                }
            }
        }

        return leftMatch;
    }

    private static bool TryLayeredAugment(
        int left,
        List<int>[] adjacency,
        int[] rightMatch,
        int[] leftMatch,
        int[] distance,
        bool[] visited)
    {
        foreach (var right in adjacency[left])
        {
            if (visited[right])
            {
                continue;
            }

            visited[right] = true;
            var next = rightMatch[right];

            if (next < 0 || (distance[next] == distance[left] + 1
                && TryLayeredAugment(next, adjacency, rightMatch, leftMatch, distance, visited)))
            {
                rightMatch[right] = left;
                leftMatch[left] = right;
                return true;
            }
        }

        return false;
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

/// <summary>Exact general-graph maximum matching for small finite witnesses (odd cycles included).</summary>
public static class GeneralMatching
{
    /// <summary>Finds a maximum matching of a general undirected graph by exact search.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>The mate per vertex, or -1 for unmatched.</returns>
    public static int[] MaximumMatching(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var adjacency = new bool[vertexCount, vertexCount];

        foreach (var (first, second) in edges)
        {
            if (first < 0 || first >= vertexCount || second < 0 || second >= vertexCount || first == second)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            adjacency[first, second] = true;
            adjacency[second, first] = true;
        }

        var best = new int[vertexCount];
        Array.Fill(best, -1);
        var current = new int[vertexCount];
        Array.Fill(current, -1);
        Search(0, adjacency, current, best, vertexCount);
        return best;
    }

    private static void Search(int start, bool[,] adjacency, int[] current, int[] best, int vertexCount)
    {
        var vertex = -1;

        for (var index = start; index < vertexCount; index++)
        {
            if (current[index] < 0)
            {
                vertex = index;
                break;
            }
        }

        if (vertex < 0)
        {
            if (MatchingSize(current) > MatchingSize(best))
            {
                Array.Copy(current, best, current.Length);
            }

            return;
        }

        for (var other = vertex + 1; other < vertexCount; other++)
        {
            if (current[other] < 0 && adjacency[vertex, other])
            {
                current[vertex] = other;
                current[other] = vertex;
                Search(vertex + 1, adjacency, current, best, vertexCount);
                current[vertex] = -1;
                current[other] = -1;
            }
        }

        Search(vertex + 1, adjacency, current, best, vertexCount);
    }

    private static int MatchingSize(int[] matching)
    {
        var count = 0;

        for (var index = 0; index < matching.Length; index++)
        {
            if (matching[index] > index)
            {
                count++;
            }
        }

        return count;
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
