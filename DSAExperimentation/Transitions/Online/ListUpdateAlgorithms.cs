namespace DSAExperimentation.Transitions.Online;

/// <summary>Move-to-front list update cost and an exact offline permutation-DP oracle.</summary>
public static class ListUpdateAlgorithms
{
    /// <summary>Move-to-front cost of a request sequence from an initial list.</summary>
    /// <param name="initial">The initial list.</param>
    /// <param name="requests">The request sequence.</param>
    /// <returns>The total access cost.</returns>
    public static int MoveToFrontCost(IReadOnlyList<int> initial, IReadOnlyList<int> requests)
    {
        var list = initial.ToList();
        var cost = 0;

        foreach (var request in requests)
        {
            var position = list.IndexOf(request);
            cost += position + 1;
            list.RemoveAt(position);
            list.Insert(0, request);
        }

        return cost;
    }

    // The costs are those of Sleator and Tarjan: an access costs the place of the item, after it the item may move forward
    // to any place for nothing, or stay, and every other exchange of two neighbors costs 1.
    /// <summary>Exact offline list-update optimum by DP over list permutations.</summary>
    /// <param name="initial">The initial list.</param>
    /// <param name="requests">The request sequence.</param>
    /// <returns>The minimum list-update cost.</returns>
    public static int OfflineOptimal(IReadOnlyList<int> initial, IReadOnlyList<int> requests)
    {
        var permutations = Permutations(initial.ToArray());
        var index = new Dictionary<string, int>();

        for (var position = 0; position < permutations.Count; position++)
        {
            index[Key(permutations[position])] = position;
        }

        var exchanges = permutations.Select(from => permutations.Select(to => Distance(from, to)).ToArray()).ToArray();
        var best = exchanges[index[Key(initial.ToArray())]];

        foreach (var request in requests)
        {
            // best[state] is the least cost of standing in a list before this access, paid exchanges included.
            var after = Enumerable.Repeat(int.MaxValue, permutations.Count).ToArray();

            for (var state = 0; state < permutations.Count; state++)
            {
                var list = permutations[state];
                var access = Array.IndexOf(list, request);

                for (var place = 0; place <= access; place++)
                {
                    var target = index[Key(MoveForward(list, access, place))];
                    after[target] = Math.Min(after[target], best[state] + access + 1);
                }
            }

            best = [.. permutations.Select((_, to) =>
                after.Select((cost, from) => cost == int.MaxValue ? cost : cost + exchanges[from][to]).Min())];
        }

        return best.Min();
    }

    private static int[] MoveForward(int[] list, int from, int to) =>
        [.. list[..to], list[from], .. list[to..from], .. list[(from + 1)..]];

    private static int Distance(int[] from, int[] to)
    {
        var order = new int[from.Length];

        for (var index = 0; index < from.Length; index++)
        {
            order[index] = Array.IndexOf(to, from[index]);
        }

        var inversions = 0;

        for (var first = 0; first < order.Length; first++)
        {
            for (var second = first + 1; second < order.Length; second++)
            {
                if (order[first] > order[second])
                {
                    inversions++;
                }
            }
        }

        return inversions;
    }

    private static List<int[]> Permutations(int[] values)
    {
        var result = new List<int[]>();
        Generate(values, 0, result);
        return result;
    }

    private static void Generate(int[] values, int position, List<int[]> result)
    {
        if (position == values.Length)
        {
            result.Add((int[])values.Clone());
            return;
        }

        for (var index = position; index < values.Length; index++)
        {
            (values[position], values[index]) = (values[index], values[position]);
            Generate(values, position + 1, result);
            (values[position], values[index]) = (values[index], values[position]);
        }
    }

    private static string Key(int[] values) => string.Join(",", values);
}
