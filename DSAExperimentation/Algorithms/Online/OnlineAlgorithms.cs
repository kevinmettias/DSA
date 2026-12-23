namespace DSAExperimentation.Algorithms.Online;

// W5 online algorithms: paging against Belady's offline optimum (LRU/FIFO/LFU/marking),
// move-to-front against an exact permutation-DP list-update oracle, break-even ski rental,
// double-coverage and work-function k-server on a line, secretary threshold selection and
// multiplicative-weights experts. Each strategy is checked against its offline reference.
/// <summary>Paging strategies and the offline Belady fault oracle.</summary>
public static class PagingAlgorithms
{
    /// <summary>Optimal paging faults by Belady's farthest-in-future eviction.</summary>
    /// <param name="requests">The request sequence.</param>
    /// <param name="cacheSize">The cache capacity.</param>
    /// <returns>The minimum fault count.</returns>
    public static int Belady(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.Belady);

    /// <summary>Least-recently-used paging faults.</summary>
    public static int LeastRecentlyUsed(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.LeastRecentlyUsed);

    /// <summary>First-in-first-out paging faults.</summary>
    public static int FirstInFirstOut(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.FirstInFirstOut);

    /// <summary>Least-frequently-used paging faults.</summary>
    public static int LeastFrequentlyUsed(IReadOnlyList<int> requests, int cacheSize) =>
        Simulate(requests, cacheSize, Eviction.LeastFrequentlyUsed);

    /// <summary>Marking/second-chance paging faults.</summary>
    public static int Marking(IReadOnlyList<int> requests, int cacheSize)
    {
        var cache = new List<int>();
        var marked = new HashSet<int>();
        var faults = 0;

        foreach (var request in requests)
        {
            if (cache.Contains(request))
            {
                marked.Add(request);
                continue;
            }

            faults++;

            if (cache.Count == cacheSize)
            {
                var evict = cache.FirstOrDefault(page => !marked.Contains(page));

                if (cache.All(marked.Contains))
                {
                    marked.Clear();
                    evict = cache[0];
                }

                cache.Remove(evict);
                marked.Remove(evict);
            }

            cache.Add(request);
            marked.Add(request);
        }

        return faults;
    }

    private enum Eviction { Belady, LeastRecentlyUsed, FirstInFirstOut, LeastFrequentlyUsed }

    private static int Simulate(IReadOnlyList<int> requests, int cacheSize, Eviction kind)
    {
        var cache = new HashSet<int>();
        var lastUsed = new Dictionary<int, int>();
        var inserted = new Dictionary<int, int>();
        var frequency = new Dictionary<int, int>();
        var faults = 0;

        for (var index = 0; index < requests.Count; index++)
        {
            var request = requests[index];

            if (cache.Contains(request))
            {
                lastUsed[request] = index;
                frequency[request]++;
                continue;
            }

            faults++;

            if (cache.Count == cacheSize)
            {
                var victim = cache
                    .OrderByDescending(page => kind == Eviction.Belady ? NextUse(requests, index, page) : 0)
                    .ThenBy(page => kind == Eviction.LeastRecentlyUsed ? lastUsed[page]
                        : kind == Eviction.FirstInFirstOut ? inserted[page] : frequency[page])
                    .First();
                cache.Remove(victim);
                lastUsed.Remove(victim);
                inserted.Remove(victim);
                frequency.Remove(victim);
            }

            cache.Add(request);
            lastUsed[request] = index;
            inserted[request] = index;
            frequency[request] = 1;
        }

        return faults;
    }

    private static int NextUse(IReadOnlyList<int> requests, int current, int page)
    {
        for (var index = current + 1; index < requests.Count; index++)
        {
            if (requests[index] == page)
            {
                return index;
            }
        }

        return int.MaxValue;
    }
}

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

        var dp = Enumerable.Repeat(int.MaxValue, permutations.Count).ToArray();
        dp[index[Key(initial.ToArray())]] = 0;

        foreach (var request in requests)
        {
            var next = Enumerable.Repeat(int.MaxValue, permutations.Count).ToArray();

            for (var state = 0; state < permutations.Count; state++)
            {
                if (dp[state] == int.MaxValue)
                {
                    continue;
                }

                for (var before = 0; before < permutations.Count; before++)
                {
                    var access = Array.IndexOf(permutations[before], request);
                    var updated = MoveToFront(permutations[before], request);
                    var target = index[Key(updated)];
                    var candidate = dp[state] + Distance(permutations[state], permutations[before]) + access + 1;
                    next[target] = Math.Min(next[target], candidate);
                }
            }

            dp = next;
        }

        return dp.Min();
    }

    private static int[] MoveToFront(int[] list, int item)
    {
        var result = new List<int> { item };
        result.AddRange(list.Where(value => value != item));
        return [.. result];
    }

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

/// <summary>Ski rental break-even and randomized threshold strategies.</summary>
public static class SkiRental
{
    /// <summary>The offline optimum paying min(days·rent, buy).</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <returns>The offline optimum cost.</returns>
    public static int OfflineOptimal(int rentalCost, int buyCost, int days) =>
        Math.Min(days * rentalCost, buyCost);

    /// <summary>Break-even strategy: rent until the accumulated rent reaches the buy price, then buy.</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <returns>The cost of the break-even strategy.</returns>
    public static int BreakEven(int rentalCost, int buyCost, int days)
    {
        var cost = 0;

        for (var day = 0; day < days; day++)
        {
            if (cost + rentalCost >= buyCost)
            {
                cost += buyCost;
                break;
            }

            cost += rentalCost;
        }

        return cost;
    }

    /// <summary>Randomized threshold strategy selecting a buy day uniformly in [1, buy/rent].</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The realized cost.</returns>
    public static int Randomized(int rentalCost, int buyCost, int days, int seed)
    {
        var threshold = Math.Max(1, buyCost / Math.Max(1, rentalCost));
        var buyDay = new Random(seed).Next(1, threshold + 1);
        var cost = 0;

        for (var day = 0; day < days; day++)
        {
            if (day + 1 >= buyDay)
            {
                cost += buyCost;
                break;
            }

            cost += rentalCost;
        }

        return cost;
    }
}

/// <summary>Double coverage and exact work-function k-server on a line.</summary>
public static class LineKServers
{
    /// <summary>Double coverage for two servers on an integer line.</summary>
    /// <param name="initial">The two initial positions, sorted.</param>
    /// <param name="requests">The request positions.</param>
    /// <returns>The total movement cost.</returns>
    public static int DoubleCoverage(int[] initial, IReadOnlyList<int> requests)
    {
        var first = Math.Min(initial[0], initial[1]);
        var second = Math.Max(initial[0], initial[1]);
        var cost = 0;

        foreach (var request in requests)
        {
            if (request <= first)
            {
                var distance = first - request;
                cost += 2 * distance;
                first = request;
                second = Math.Max(request, second - distance);
            }
            else if (request >= second)
            {
                var distance = request - second;
                cost += 2 * distance;
                second = request;
                first = Math.Min(second, first + distance);
            }
            else
            {
                var left = request - first;
                var right = second - request;

                if (left <= right)
                {
                    cost += 2 * left;
                    first = request;
                    second -= left;
                }
                else
                {
                    cost += 2 * right;
                    second = request;
                    first += right;
                }
            }
        }

        return cost;
    }

    /// <summary>Exact work-function offline optimum for two servers on a line.</summary>
    /// <param name="initial">The initial positions.</param>
    /// <param name="requests">The request positions.</param>
    /// <param name="maxPosition">The inclusive maximum line position.</param>
    /// <returns>The minimum total movement.</returns>
    public static int WorkFunctionOptimal(int[] initial, IReadOnlyList<int> requests, int maxPosition)
    {
        var dp = new Dictionary<(int First, int Second), int>
        {
            [(Math.Min(initial[0], initial[1]), Math.Max(initial[0], initial[1]))] = 0,
        };

        foreach (var request in requests)
        {
            var next = new Dictionary<(int First, int Second), int>();

            foreach (var pair in dp)
            {
                var (first, second) = pair.Key;
                Relax(next, (Math.Min(request, second), Math.Max(request, second)), pair.Value + Math.Abs(first - request));
                Relax(next, (Math.Min(first, request), Math.Max(first, request)), pair.Value + Math.Abs(second - request));
            }

            dp = next;
        }

        return dp.Values.Min();
    }

    /// <summary>Two-server work-function online algorithm minimizing work function plus move distance.</summary>
    /// <param name="initial">The initial server positions.</param>
    /// <param name="requests">The online request sequence.</param>
    /// <param name="maxPosition">The inclusive maximum line position.</param>
    /// <returns>The total online movement cost.</returns>
    public static int WorkFunctionOnline(int[] initial, IReadOnlyList<int> requests, int maxPosition)
    {
        ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(requests);
        if (initial.Length != 2)
        {
            throw new ArgumentException("Exactly two initial server positions are required.", nameof(initial));
        }

        var current = (First: Math.Min(initial[0], initial[1]), Second: Math.Max(initial[0], initial[1]));
        var workFunction = new Dictionary<(int First, int Second), int> { [current] = 0 };
        var movement = 0;

        foreach (var request in requests)
        {
            var nextWork = new Dictionary<(int First, int Second), int>();
            foreach (var pair in workFunction)
            {
                var (first, second) = pair.Key;
                Relax(nextWork, (Math.Min(request, second), Math.Max(request, second)),
                    pair.Value + Math.Abs(first - request));
                Relax(nextWork, (Math.Min(first, request), Math.Max(first, request)),
                    pair.Value + Math.Abs(second - request));
            }

            var bestState = current;
            var bestScore = int.MaxValue;
            foreach (var state in nextWork.Keys)
            {
                var distance = MoveDistance(current, state);
                var score = nextWork[state] + distance;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestState = state;
                }
            }

            movement += MoveDistance(current, bestState);
            current = bestState;
            workFunction = nextWork;
        }

        return movement;
    }

    private static int MoveDistance((int First, int Second) from, (int First, int Second) to)
    {
        var direct = Math.Abs(from.First - to.First) + Math.Abs(from.Second - to.Second);
        var swapped = Math.Abs(from.First - to.Second) + Math.Abs(from.Second - to.First);
        return Math.Min(direct, swapped);
    }

    private static void Relax(Dictionary<(int First, int Second), int> next, (int First, int Second) state, int value)
    {
        if (!next.TryGetValue(state, out var current) || value < current)
        {
            next[state] = value;
        }
    }
}

/// <summary>Secretary threshold selection against the offline maximum.</summary>
public static class Secretary
{
    /// <summary>The offline best candidate value.</summary>
    /// <param name="values">The candidate values in arrival order.</param>
    /// <returns>The maximum value.</returns>
    public static int OfflineOptimal(IReadOnlyList<int> values) => values.Max();

    /// <summary>Sample-then-pick threshold strategy.</summary>
    /// <param name="values">The candidate values in arrival order.</param>
    /// <param name="sampleSize">The initial sample size.</param>
    /// <returns>The selected value, or zero if none selected.</returns>
    public static int ThresholdStrategy(IReadOnlyList<int> values, int sampleSize)
    {
        if (sampleSize >= values.Count)
        {
            return values.Count == 0 ? 0 : values[^1];
        }

        var threshold = values.Take(sampleSize).DefaultIfEmpty(int.MinValue).Max();

        for (var index = sampleSize; index < values.Count; index++)
        {
            if (values[index] > threshold)
            {
                return values[index];
            }
        }

        return values[^1];
    }
}

/// <summary>Multiplicative-weights experts with regret comparison to the best expert.</summary>
public static class MultiplicativeWeights
{
    /// <summary>Runs hedge/MWU over expert losses in [0, 1].</summary>
    /// <param name="expertLosses">Losses indexed [round][expert].</param>
    /// <param name="eta">The learning rate.</param>
    /// <returns>The cumulative algorithm loss and the best expert's loss.</returns>
    public static (double AlgorithmLoss, double BestExpertLoss) Run(double[][] expertLosses, double eta)
    {
        ArgumentNullException.ThrowIfNull(expertLosses);

        if (expertLosses.Length == 0)
        {
            return (0, 0);
        }

        var experts = expertLosses[0].Length;
        var weights = Enumerable.Repeat(1.0, experts).ToArray();
        var algorithmLoss = 0.0;
        var expertTotals = new double[experts];

        foreach (var round in expertLosses)
        {
            var totalWeight = weights.Sum();
            var distribution = weights.Select(weight => weight / totalWeight).ToArray();

            for (var expert = 0; expert < experts; expert++)
            {
                algorithmLoss += distribution[expert] * round[expert];
                expertTotals[expert] += round[expert];
                weights[expert] *= Math.Exp(-eta * round[expert]);
            }

            var normalizer = weights.Sum();

            for (var expert = 0; expert < experts; expert++)
            {
                weights[expert] /= normalizer;
            }
        }

        return (algorithmLoss, expertTotals.Min());
    }
}
