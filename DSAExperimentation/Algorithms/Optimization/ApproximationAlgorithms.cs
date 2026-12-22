using DSAExperimentation.Domain.Mathematics.Optimization;

namespace DSAExperimentation.Algorithms.Optimization;

// W4 exact oracles and ratio-bounded approximation engines over plain optimization models:
// knapsack exact and FPTAS, greedy set cover, maximal-matching vertex cover, bin packing
// heuristics, farthest-first k-center, and TSP MST-double/Christofides against Held-Karp.
/// <summary>Exact offline oracles used to validate approximation ratios.</summary>
public static class ExactOracles
{
    /// <summary>Exact 0/1 knapsack maximum value by capacity DP.</summary>
    /// <param name="instance">The knapsack instance.</param>
    /// <returns>The exact optimum.</returns>
    public static int Knapsack(KnapsackInstance instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        var dp = new int[instance.Capacity + 1];

        for (var item = 0; item < instance.Count; item++)
        {
            for (var weight = instance.Capacity; weight >= instance.Weights[item]; weight--)
            {
                dp[weight] = Math.Max(dp[weight], dp[weight - instance.Weights[item]] + instance.Values[item]);
            }
        }

        return dp[instance.Capacity];
    }

    /// <summary>Exact set cover by subset enumeration.</summary>
    /// <param name="instance">The set-cover instance.</param>
    /// <returns>The exact minimum cover size.</returns>
    public static int SetCover(SetCoverInstance instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        var setCount = instance.Sets.Count;
        var best = int.MaxValue;

        for (var mask = 0; mask < (1 << setCount); mask++)
        {
            var count = System.Numerics.BitOperations.PopCount((uint)mask);

            if (count >= best)
            {
                continue;
            }

            var covered = new bool[instance.UniverseSize];

            for (var set = 0; set < setCount; set++)
            {
                if ((mask & (1 << set)) == 0)
                {
                    continue;
                }

                foreach (var element in instance.Sets[set])
                {
                    covered[element] = true;
                }
            }

            if (covered.All(value => value))
            {
                best = count;
            }
        }

        return best;
    }

    /// <summary>Exact minimum vertex cover by subset enumeration.</summary>
    /// <param name="graph">The graph.</param>
    /// <returns>The minimum cover size.</returns>
    public static int VertexCover(UndirectedGraphInstance graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var best = graph.VertexCount;

        for (var mask = 0; mask < (1 << graph.VertexCount); mask++)
        {
            var size = System.Numerics.BitOperations.PopCount((uint)mask);

            if (size >= best)
            {
                continue;
            }

            if (graph.Edges.All(edge =>
                (mask & (1 << edge.First)) != 0 || (mask & (1 << edge.Second)) != 0))
            {
                best = size;
            }
        }

        return best;
    }
}

/// <summary>Knapsack exact DP and FPTAS approximation.</summary>
public static class KnapsackApproximation
{
    /// <summary>Exact 0/1 knapsack optimum.</summary>
    /// <param name="instance">The instance.</param>
    /// <returns>The optimum value.</returns>
    public static int Exact(KnapsackInstance instance) => ExactOracles.Knapsack(instance);

    /// <summary>FPTAS for 0/1 knapsack with guarantee at least (1 − epsilon) OPT.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="epsilon">The relative error bound in (0, 1].</param>
    /// <returns>The value of the scaled optimum subset.</returns>
    public static int Fptas(KnapsackInstance instance, double epsilon)
    {
        ArgumentNullException.ThrowIfNull(instance);

        if (epsilon <= 0 || epsilon > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon));
        }

        var maximum = instance.Values.Max();
        var scale = epsilon * maximum / Math.Max(1, instance.Count);
        var dpScaled = new long[instance.Capacity + 1];
        var dpActual = new int[instance.Capacity + 1];
        Array.Fill(dpScaled, long.MinValue);
        dpScaled[0] = 0;

        for (var item = 0; item < instance.Count; item++)
        {
            var scaledValue = (long)Math.Floor(instance.Values[item] / scale);
            var weight = instance.Weights[item];

            for (var capacity = instance.Capacity; capacity >= weight; capacity--)
            {
                if (dpScaled[capacity - weight] == long.MinValue)
                {
                    continue;
                }

                var candidateScaled = dpScaled[capacity - weight] + scaledValue;
                var candidateActual = dpActual[capacity - weight] + instance.Values[item];

                if (candidateScaled > dpScaled[capacity]
                    || (candidateScaled == dpScaled[capacity] && candidateActual > dpActual[capacity]))
                {
                    dpScaled[capacity] = candidateScaled;
                    dpActual[capacity] = candidateActual;
                }
            }
        }

        var best = 0;

        for (var capacity = 0; capacity <= instance.Capacity; capacity++)
        {
            if (dpScaled[capacity] != long.MinValue)
            {
                best = Math.Max(best, dpActual[capacity]);
            }
        }

        return best;
    }
}

/// <summary>Greedy set cover with the ln n approximation bound.</summary>
public static class SetCoverApproximation
{
    /// <summary>Greedy set cover choosing the largest uncovered gain at each step.</summary>
    /// <param name="instance">The instance.</param>
    /// <returns>The chosen set indices.</returns>
    public static IReadOnlyList<int> Greedy(SetCoverInstance instance)
    {
        ArgumentNullException.ThrowIfNull(instance);
        var uncovered = Enumerable.Range(0, instance.UniverseSize).ToHashSet();
        var chosen = new List<int>();

        while (uncovered.Count > 0)
        {
            var bestSet = -1;
            var bestGain = 0;

            for (var set = 0; set < instance.Sets.Count; set++)
            {
                var gain = instance.Sets[set].Count(uncovered.Contains);

                if (gain > bestGain)
                {
                    bestGain = gain;
                    bestSet = set;
                }
            }

            if (bestSet < 0)
            {
                throw new InvalidOperationException("The sets do not cover the universe.");
            }

            chosen.Add(bestSet);

            foreach (var element in instance.Sets[bestSet])
            {
                uncovered.Remove(element);
            }
        }

        return chosen;
    }
}

/// <summary>2-approximate vertex cover via maximal matching and graph bin-packing heuristics.</summary>
public static class GraphApproximation
{
    /// <summary>Vertex cover from a greedy maximal matching, within 2·OPT.</summary>
    /// <param name="graph">The graph.</param>
    /// <returns>The covered vertex set.</returns>
    public static IReadOnlyList<int> VertexCoverByMaximalMatching(UndirectedGraphInstance graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var matched = new bool[graph.VertexCount];
        var cover = new HashSet<int>();

        foreach (var edge in graph.Edges)
        {
            if (matched[edge.First] || matched[edge.Second])
            {
                continue;
            }

            matched[edge.First] = true;
            matched[edge.Second] = true;
            cover.Add(edge.First);
            cover.Add(edge.Second);
        }

        return [.. cover.Order()];
    }

    /// <summary>First-fit bin packing.</summary>
    /// <param name="itemSizes">The item sizes.</param>
    /// <param name="capacity">The bin capacity.</param>
    /// <returns>The number of bins.</returns>
    public static int FirstFit(IReadOnlyList<int> itemSizes, int capacity)
    {
        var remaining = new List<int>();

        foreach (var size in itemSizes)
        {
            var placed = false;

            for (var bin = 0; bin < remaining.Count; bin++)
            {
                if (remaining[bin] >= size)
                {
                    remaining[bin] -= size;
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                remaining.Add(capacity - size);
            }
        }

        return remaining.Count;
    }

    /// <summary>Best-fit bin packing choosing the tightest remaining bin.</summary>
    /// <param name="itemSizes">The item sizes.</param>
    /// <param name="capacity">The bin capacity.</param>
    /// <returns>The number of bins.</returns>
    public static int BestFit(IReadOnlyList<int> itemSizes, int capacity)
    {
        var remaining = new List<int>();

        foreach (var size in itemSizes)
        {
            var bestBin = -1;
            var bestRemaining = int.MaxValue;

            for (var bin = 0; bin < remaining.Count; bin++)
            {
                if (remaining[bin] >= size && remaining[bin] < bestRemaining)
                {
                    bestRemaining = remaining[bin];
                    bestBin = bin;
                }
            }

            if (bestBin < 0)
            {
                remaining.Add(capacity - size);
            }
            else
            {
                remaining[bestBin] -= size;
            }
        }

        return remaining.Count;
    }

    /// <summary>Next-fit bin packing closing each bin before opening the next.</summary>
    /// <param name="itemSizes">The item sizes.</param>
    /// <param name="capacity">The bin capacity.</param>
    /// <returns>The number of bins.</returns>
    public static int NextFit(IReadOnlyList<int> itemSizes, int capacity)
    {
        var bins = 0;
        var current = 0;

        foreach (var size in itemSizes)
        {
            if (current + size <= capacity)
            {
                current += size;
            }
            else
            {
                bins++;
                current = size;
            }
        }

        return bins + (current > 0 ? 1 : 0);
    }
}

/// <summary>Farthest-first k-center approximation.</summary>
public static class KCenterApproximation
{
    /// <summary>Farthest-first k-center giving a 2-approximation in metric spaces.</summary>
    /// <param name="sites">The sites.</param>
    /// <param name="centers">The number of centers.</param>
    /// <returns>The center indices and covering radius.</returns>
    public static (int[] CenterIndices, double Radius) FarthestFirst(IReadOnlyList<PlanarSite> sites, int centers)
    {
        ArgumentNullException.ThrowIfNull(sites);

        if (centers < 1 || centers > sites.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(centers));
        }

        var chosen = new List<int> { 0 };
        var distances = sites.Select(site => Distance(site, sites[0])).ToArray();

        while (chosen.Count < centers)
        {
            var farthest = 0;

            for (var index = 0; index < sites.Count; index++)
            {
                if (distances[index] > distances[farthest])
                {
                    farthest = index;
                }
            }

            chosen.Add(farthest);

            for (var index = 0; index < sites.Count; index++)
            {
                distances[index] = Math.Min(distances[index], Distance(sites[index], sites[farthest]));
            }
        }

        var radius = 0.0;

        for (var index = 0; index < sites.Count; index++)
        {
            var nearest = chosen.Min(center => Distance(sites[index], sites[center]));
            radius = Math.Max(radius, nearest);
        }

        return ([.. chosen.Order()], radius);
    }

    /// <summary>Exact k-center optimum by enumerating center subsets.</summary>
    /// <param name="sites">The sites.</param>
    /// <param name="centers">The number of centers.</param>
    /// <returns>The optimal covering radius.</returns>
    public static double ExactRadius(IReadOnlyList<PlanarSite> sites, int centers)
    {
        var best = double.PositiveInfinity;
        var n = sites.Count;

        for (var mask = 0; mask < (1 << n); mask++)
        {
            if (System.Numerics.BitOperations.PopCount((uint)mask) != centers)
            {
                continue;
            }

            var radius = 0.0;

            for (var point = 0; point < n; point++)
            {
                var nearest = double.PositiveInfinity;

                for (var center = 0; center < n; center++)
                {
                    if ((mask & (1 << center)) != 0)
                    {
                        nearest = Math.Min(nearest, Distance(sites[point], sites[center]));
                    }
                }

                radius = Math.Max(radius, nearest);
            }

            best = Math.Min(best, radius);
        }

        return best;
    }

    private static double Distance(PlanarSite left, PlanarSite right) =>
        Math.Sqrt(Math.Pow(left.X - right.X, 2.0) + Math.Pow(left.Y - right.Y, 2.0));
}

/// <summary>Held-Karp exact TSP and MST-double/Christofides approximations.</summary>
public static class TravelingSalesmanApproximation
{
    /// <summary>Exact Held-Karp TSP tour cost for a small complete metric.</summary>
    /// <param name="distances">The symmetric distance matrix.</param>
    /// <returns>The exact optimal tour cost.</returns>
    public static double Exact(double[][] distances)
    {
        ArgumentNullException.ThrowIfNull(distances);
        var n = distances.Length;
        var dp = new double[1 << n, n];

        for (var mask = 0; mask < 1 << n; mask++)
        {
            for (var last = 0; last < n; last++)
            {
                dp[mask, last] = double.PositiveInfinity;
            }
        }

        dp[1, 0] = 0;

        for (var mask = 1; mask < 1 << n; mask++)
        {
            for (var last = 0; last < n; last++)
            {
                if ((mask & (1 << last)) == 0 || double.IsPositiveInfinity(dp[mask, last]))
                {
                    continue;
                }

                for (var next = 0; next < n; next++)
                {
                    if ((mask & (1 << next)) != 0)
                    {
                        continue;
                    }

                    var nextMask = mask | (1 << next);
                    dp[nextMask, next] = Math.Min(dp[nextMask, next], dp[mask, last] + distances[last][next]);
                }
            }
        }

        var full = (1 << n) - 1;
        var best = double.PositiveInfinity;

        for (var last = 1; last < n; last++)
        {
            best = Math.Min(best, dp[full, last] + distances[last][0]);
        }

        return best;
    }

    /// <summary>MST-double TSP tour cost, within 2·OPT for metric instances.</summary>
    /// <param name="distances">The symmetric distance matrix.</param>
    /// <returns>The shortcut tour cost.</returns>
    public static double MstDouble(double[][] distances)
    {
        var (adjacency, _) = BuildMst(distances);
        var order = Preorder(adjacency, 0);
        return TourCost(order, distances);
    }

    /// <summary>Christofides TSP tour cost, within 1.5·OPT for metric instances.</summary>
    /// <param name="distances">The symmetric distance matrix.</param>
    /// <returns>The shortcut tour cost.</returns>
    public static double Christofides(double[][] distances)
    {
        var (adjacency, degree) = BuildMst(distances);
        var odd = Enumerable.Range(0, distances.Length).Where(vertex => degree[vertex] % 2 == 1).ToList();
        var matching = MinimumPerfectMatching(odd, distances);
        var graph = adjacency.Select(list => new List<int>(list)).ToArray();

        for (var index = 0; index < odd.Count; index += 2)
        {
            var first = odd[index];
            var second = odd[index + 1];
            graph[first].Add(second);
            graph[second].Add(first);
        }

        var order = new List<int>();
        var used = new bool[graph.Length];
        Euler(graph, 0, order, used);
        var seen = new HashSet<int>();
        var tour = new List<int>();

        foreach (var vertex in order)
        {
            if (seen.Add(vertex))
            {
                tour.Add(vertex);
            }
        }

        return TourCost(tour, distances);
    }

    private static (List<int>[] Adjacency, int[] Degree) BuildMst(double[][] distances)
    {
        var n = distances.Length;
        var inTree = new bool[n];
        var key = Enumerable.Repeat(double.PositiveInfinity, n).ToArray();
        var parent = Enumerable.Repeat(-1, n).ToArray();
        var adjacency = new List<int>[n];
        var degree = new int[n];

        for (var index = 0; index < n; index++)
        {
            adjacency[index] = [];
        }

        key[0] = 0;

        for (var step = 0; step < n; step++)
        {
            var next = -1;

            for (var vertex = 0; vertex < n; vertex++)
            {
                if (!inTree[vertex] && (next < 0 || key[vertex] < key[next]))
                {
                    next = vertex;
                }
            }

            inTree[next] = true;

            if (parent[next] >= 0)
            {
                adjacency[next].Add(parent[next]);
                adjacency[parent[next]].Add(next);
                degree[next]++;
                degree[parent[next]]++;
            }

            for (var other = 0; other < n; other++)
            {
                if (!inTree[other] && distances[next][other] < key[other])
                {
                    key[other] = distances[next][other];
                    parent[other] = next;
                }
            }
        }

        return (adjacency, degree);
    }

    private static void Euler(List<int>[] graph, int vertex, List<int> order, bool[] used)
    {
        while (graph[vertex].Count > 0)
        {
            var target = graph[vertex][^1];
            graph[vertex].RemoveAt(graph[vertex].Count - 1);
            var reverse = graph[target].IndexOf(vertex);

            if (reverse >= 0)
            {
                graph[target].RemoveAt(reverse);
            }

            Euler(graph, target, order, used);
        }

        order.Add(vertex);
    }

    private static List<int> Preorder(List<int>[] adjacency, int root)
    {
        var order = new List<int>();
        Preorder(adjacency, root, -1, order);
        return order;
    }

    private static void Preorder(List<int>[] adjacency, int vertex, int parent, List<int> order)
    {
        order.Add(vertex);

        foreach (var child in adjacency[vertex])
        {
            if (child != parent)
            {
                Preorder(adjacency, child, vertex, order);
            }
        }
    }

    private static double TourCost(List<int> tour, double[][] distances)
    {
        var cost = 0.0;

        for (var index = 0; index < tour.Count; index++)
        {
            cost += distances[tour[index]][tour[(index + 1) % tour.Count]];
        }

        return cost;
    }

    private static double MinimumPerfectMatching(List<int> odd, double[][] distances)
    {
        if (odd.Count == 0)
        {
            return 0.0;
        }

        var first = odd[0];
        var best = double.PositiveInfinity;

        for (var index = 1; index < odd.Count; index++)
        {
            var second = odd[index];
            var remaining = odd.Where((_, position) => position != 0 && position != index).ToList();
            best = Math.Min(best, distances[first][second] + MinimumPerfectMatching(remaining, distances));
        }

        return best;
    }
}
