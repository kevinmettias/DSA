using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

using BoolEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, bool>;
using PairEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, (int First, int Second)>;
using DoubleEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, double>;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// One search, three path problems, each against an independent answer on random directed graphs: under
// min-plus the search is Dijkstra's distances, under max-min it is the widest-path row the all-pairs
// closure computes for the source, under or-and it is reachability. A vertex the source cannot reach
// stays unset in every case.
public sealed class SemiringPathSearchTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 40;
    private const int EdgeCount = 70;
    private const int MaxWeight = 9;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void FromSource_OverMinPlus_IsDijkstra()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (adjacency, source) = (RandomGraph(random), random.Next(VertexCount));
            var weighted = new IntGraph(adjacency);

            var search = SemiringPathSearch.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);
            var dijkstra = ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(dijkstra.TryGetValue(vertex, out var expected), search.TryGetValue(vertex, out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }

    [Fact]
    public void FromSource_OverMaxMin_IsTheClosuresWidestPathRow()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (adjacency, source) = (RandomGraph(random), random.Next(VertexCount));
            var closure = ClosureOf<MaxMin<int>>(adjacency);

            var search = SemiringPathSearch.FromSource<MaxMin<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(new IntGraph(adjacency), Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                var reached = closure[source, vertex] != MaxMin<int>.Zero;
                Assert.Equal(reached, search.TryGetValue(vertex, out var width));
                Assert.Equal(reached ? closure[source, vertex] : 0, width);
            }
        }
    }

    [Fact]
    public void FromSource_OverOrAnd_IsReachability()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (adjacency, source) = (RandomGraph(random), random.Next(VertexCount));
            var reachable = adjacency.Select(edges => edges.Select(edge => (true, edge.Target)).ToList()).ToArray();
            var closure = ClosureOf<MinPlus<int>>(adjacency);

            var search = SemiringPathSearch.FromSource<BooleanSemiring, BoolGraph, ArrayVertices<int>, int, BoolEdges, bool>(new BoolGraph(reachable), Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(closure[source, vertex] != MinPlus<int>.Zero, search.TryGetValue(vertex, out _));
            }
        }
    }

    // Shortest distance, then fewest edges among the shortest: edge values (weight, 1) under the
    // lexicographic product of min-plus with itself, against Bellman-Ford relaxing the same pairs in
    // lexicographic order. Weights repeat, so ties in distance - where the hop count decides - are common.
    [Fact]
    public void FromSource_OverALexicographicPair_IsShortestThenFewestEdges()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (adjacency, source) = (RandomGraph(random), random.Next(VertexCount));
            var pairs = adjacency.Select(edges => edges.Select(edge => ((edge.Weight, 1), edge.Target)).ToList()).ToArray();
            var reference = LexicographicBellmanFord(adjacency, source);

            var search = SemiringPathSearch.FromSource<
                LexicographicProduct<MinPlus<int>, MinPlus<int>, int, int>, PairGraph, ArrayVertices<int>, int, PairEdges, (int First, int Second)>(
                new PairGraph(pairs), Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(reference[vertex] is not null, search.TryGetValue(vertex, out var found));
                if (reference[vertex] is { } expected)
                {
                    Assert.Equal(expected, found);
                }
            }
        }
    }

    // The most reliable path: dyadic edge probabilities under max-times, against the likeliest of every
    // simple path, enumerated, on small graphs. Products are formed in path order on both sides and are
    // exact, so the values compare equal, not merely close.
    [Fact]
    public void FromSource_OverMaxTimes_IsTheMostReliablePath()
    {
        const int Small = 7;
        double[] probabilities = [0.25, 0.5, 0.75, 1];
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, Small)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = Enumerable.Range(0, Small).Select(_ => new List<(double Value, int Target)>()).ToArray();
            for (var edge = 0; edge < Small * 2; edge++)
            {
                adjacency[random.Next(Small)].Add((probabilities[random.Next(probabilities.Length)], random.Next(Small)));
            }

            var search = SemiringPathSearch.FromSource<MaxTimes<double>, DoubleGraph, ArrayVertices<int>, int, DoubleEdges, double>(
                new DoubleGraph(adjacency), universe, 0);

            for (var target = 0; target < Small; target++)
            {
                var likeliest = LikeliestSimplePath(adjacency, 0, target);
                Assert.Equal(likeliest > 0, search.TryGetValue(target, out var found));
                Assert.Equal(likeliest, found);
            }
        }
    }

    // A path whose length overflows a double: MinPlus over double reaches its end at positive infinity,
    // a value that is not its MaxValue zero, so the vertex reads as reached; the floating realization's
    // zero is that infinity, and the vertex stays unreached.
    [Fact]
    public void FromSource_AnOverflowingPath_IsUnreachedOnlyUnderTheFloatingRealization()
    {
        var universe = new ArrayVertices<int>([0, 1, 2]);
        var chain = new DoubleGraph([[(1e308, 1)], [(1e308, 2)], []]);

        var saturating = SemiringPathSearch.FromSource<MinPlus<double>, DoubleGraph, ArrayVertices<int>, int, DoubleEdges, double>(chain, universe, 0);
        var floating = SemiringPathSearch.FromSource<FloatingMinPlus<double>, DoubleGraph, ArrayVertices<int>, int, DoubleEdges, double>(chain, universe, 0);

        Assert.True(saturating.TryGetValue(2, out var infinite));
        Assert.Equal(double.PositiveInfinity, infinite);
        Assert.False(floating.TryGetValue(2, out _));
        Assert.True(floating.TryGetValue(1, out var oneEdge));
        Assert.Equal(1e308, oneEdge);
    }

    [Fact]
    public void SemiringOrder_OverMinPlus_IsTheMinimumFirstOrder()
    {
        int[] samples = [0, 1, 4, 9, int.MaxValue];

        foreach (var a in samples)
        {
            foreach (var b in samples)
            {
                Assert.Equal(MinHeapOrder<int>.HasPriority(a, b), SemiringOrder<MinPlus<int>, int>.HasPriority(a, b));
            }
        }
    }

    private static (int Distance, int Hops)?[] LexicographicBellmanFord(List<(int Weight, int Target)>[] adjacency, int source)
    {
        var best = new (int Distance, int Hops)?[VertexCount];
        best[source] = (0, 0);

        for (var round = 0; round < VertexCount; round++)
        {
            for (var from = 0; from < VertexCount; from++)
            {
                if (best[from] is not { } reached)
                {
                    continue;
                }

                foreach (var (weight, to) in adjacency[from])
                {
                    var candidate = (reached.Distance + weight, reached.Hops + 1);
                    if (best[to] is not { } known || candidate.CompareTo(known) < 0)
                    {
                        best[to] = candidate;
                    }
                }
            }
        }

        return best;
    }

    private static double LikeliestSimplePath(List<(double Value, int Target)>[] adjacency, int from, int to)
    {
        if (from == to)
        {
            return 1;
        }

        var best = 0.0;
        var onPath = new HashSet<int> { from };

        void Extend(int vertex, double probability)
        {
            foreach (var (value, target) in adjacency[vertex])
            {
                if (onPath.Contains(target))
                {
                    continue;
                }

                var through = probability * value;
                if (target == to)
                {
                    best = Math.Max(best, through);
                    continue;
                }

                onPath.Add(target);
                Extend(target, through);
                onPath.Remove(target);
            }
        }

        Extend(from, 1);
        return best;
    }

    private static int[,] ClosureOf<TSemiring>(List<(int Weight, int Target)>[] adjacency)
        where TSemiring : struct, IIdempotentSemiring<int>
    {
        var matrix = new int[VertexCount, VertexCount];

        for (var from = 0; from < VertexCount; from++)
        {
            for (var to = 0; to < VertexCount; to++)
            {
                matrix[from, to] = from == to ? TSemiring.One : TSemiring.Zero;
            }

            foreach (var (weight, to) in adjacency[from].Where(edge => edge.Target != from))
            {
                matrix[from, to] = TSemiring.Add(matrix[from, to], weight);
            }
        }

        AlgebraicPathClosure.Close<TSemiring, int>(matrix);
        return matrix;
    }

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(1, MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct PairGraph(List<((int First, int Second) Value, int Target)>[] adjacency) : IWeightedSuccessors<int, PairEdges, (int First, int Second)>
    {
        public PairEdges Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct DoubleGraph(List<(double Value, int Target)>[] adjacency) : IWeightedSuccessors<int, DoubleEdges, double>
    {
        public DoubleEdges Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct BoolGraph(List<(bool Value, int Target)>[] adjacency) : IWeightedSuccessors<int, BoolEdges, bool>
    {
        public BoolEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
