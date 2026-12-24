namespace DSAExperimentation.Algorithms.Joins;

/// <summary>Nested-loop, hash and merge equi-join engines over key-value relations.</summary>
public static class JoinAlgorithms
{
    /// <summary>Nested-loop equi-join baseline.</summary>
    /// <param name="left">The left relation.</param>
    /// <param name="right">The right relation.</param>
    /// <returns>Matching joined triples.</returns>
    public static IReadOnlyList<(int Key, string Left, string Right)> NestedLoop(
        IReadOnlyList<(int Key, string Value)> left,
        IReadOnlyList<(int Key, string Value)> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var result = new List<(int Key, string Left, string Right)>();

        foreach (var first in left)
        {
            foreach (var second in right)
            {
                if (first.Key == second.Key)
                {
                    result.Add((first.Key, first.Value, second.Value));
                }
            }
        }

        return [.. result.OrderBy(row => row.Key).ThenBy(row => row.Left).ThenBy(row => row.Right)];
    }

    /// <summary>Hash equi-join.</summary>
    /// <param name="left">The left relation.</param>
    /// <param name="right">The right relation.</param>
    /// <returns>The same joined relation as nested loop.</returns>
    public static IReadOnlyList<(int Key, string Left, string Right)> HashJoin(
        IReadOnlyList<(int Key, string Value)> left,
        IReadOnlyList<(int Key, string Value)> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var buckets = new Dictionary<int, List<string>>();

        foreach (var row in left)
        {
            if (!buckets.TryGetValue(row.Key, out var values))
            {
                values = [];
                buckets[row.Key] = values;
            }

            values.Add(row.Value);
        }

        var result = new List<(int Key, string Left, string Right)>();

        foreach (var row in right)
        {
            if (buckets.TryGetValue(row.Key, out var values))
            {
                result.AddRange(values.Select(value => (row.Key, value, row.Value)));
            }
        }

        return [.. result.OrderBy(row => row.Key).ThenBy(row => row.Left).ThenBy(row => row.Right)];
    }

    /// <summary>Sort-merge equi-join.</summary>
    /// <param name="left">The left relation.</param>
    /// <param name="right">The right relation.</param>
    /// <returns>The same joined relation as nested loop.</returns>
    public static IReadOnlyList<(int Key, string Left, string Right)> MergeJoin(
        IReadOnlyList<(int Key, string Value)> left,
        IReadOnlyList<(int Key, string Value)> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var first = left.OrderBy(row => row.Key).ToArray();
        var second = right.OrderBy(row => row.Key).ToArray();
        var result = new List<(int Key, string Left, string Right)>();
        var leftIndex = 0;
        var rightIndex = 0;

        while (leftIndex < first.Length && rightIndex < second.Length)
        {
            if (first[leftIndex].Key < second[rightIndex].Key)
            {
                leftIndex++;
            }
            else if (first[leftIndex].Key > second[rightIndex].Key)
            {
                rightIndex++;
            }
            else
            {
                var key = first[leftIndex].Key;
                var leftEnd = leftIndex;
                var rightEnd = rightIndex;

                while (leftEnd < first.Length && first[leftEnd].Key == key)
                {
                    leftEnd++;
                }

                while (rightEnd < second.Length && second[rightEnd].Key == key)
                {
                    rightEnd++;
                }

                for (var firstRow = leftIndex; firstRow < leftEnd; firstRow++)
                {
                    for (var secondRow = rightIndex; secondRow < rightEnd; secondRow++)
                    {
                        result.Add((key, first[firstRow].Value, second[secondRow].Value));
                    }
                }

                leftIndex = leftEnd;
                rightIndex = rightEnd;
            }
        }

        return [.. result.OrderBy(row => row.Key).ThenBy(row => row.Left).ThenBy(row => row.Right)];
    }

    /// <summary>Brute-force minimum left-deep join cost over all relation orders.</summary>
    /// <param name="sizes">The input relation cardinalities.</param>
    /// <returns>The minimum cost over all permutations.</returns>
    public static long BruteForceJoinCost(IReadOnlyList<int> sizes)
    {
        RequireRelations(sizes);
        return Permutations(sizes.ToArray(), 0).Min(order => LeftDeepCost(order));
    }

    /// <summary>DP join ordering over subsets matching the brute-force optimum.</summary>
    /// <param name="sizes">The input relation cardinalities.</param>
    /// <returns>The optimal left-deep cost.</returns>
    public static long OptimalJoinCost(IReadOnlyList<int> sizes)
    {
        RequireRelations(sizes);
        var n = sizes.Count;
        var dp = new long[1 << n];
        Array.Fill(dp, long.MaxValue);

        for (var index = 0; index < n; index++)
        {
            dp[1 << index] = sizes[index];
        }

        for (var mask = 1; mask < 1 << n; mask++)
        {
            for (var next = 0; next < n; next++)
            {
                if ((mask & (1 << next)) != 0)
                {
                    continue;
                }

                var candidate = dp[mask] + ResultSize(sizes, mask) * sizes[next];
                var target = mask | (1 << next);
                dp[target] = Math.Min(dp[target], candidate);
            }
        }

        return dp[(1 << n) - 1];
    }

    private static void RequireRelations(IReadOnlyList<int> sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        if (sizes.Count == 0)
        {
            throw new ArgumentException("A join needs at least one relation.", nameof(sizes));
        }
    }

    private static long LeftDeepCost(int[] order)
    {
        long cost = order[0];
        long resultSize = order[0];

        for (var index = 1; index < order.Length; index++)
        {
            cost += resultSize * order[index];
            resultSize = Math.Max(resultSize, order[index]);
        }

        return cost;
    }

    private static long ResultSize(IReadOnlyList<int> sizes, int mask)
    {
        long max = 0;

        for (var index = 0; index < sizes.Count; index++)
        {
            if ((mask & (1 << index)) != 0)
            {
                max = Math.Max(max, sizes[index]);
            }
        }

        return max;
    }

    private static List<int[]> Permutations(int[] values, int position)
    {
        var result = new List<int[]>();

        if (position == values.Length)
        {
            result.Add((int[])values.Clone());
            return result;
        }

        for (var index = position; index < values.Length; index++)
        {
            (values[position], values[index]) = (values[index], values[position]);
            result.AddRange(Permutations(values, position + 1));
            (values[position], values[index]) = (values[index], values[position]);
        }

        return result;
    }
}
