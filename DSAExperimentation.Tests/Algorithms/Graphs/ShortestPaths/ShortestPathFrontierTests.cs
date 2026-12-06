using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

using Candidate = (DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode Node, int Priority);
using Edges = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode, int>;
using Order = DSAExperimentation.DataStructures.Graphs.ShortestPaths.ByPriorityOrder<
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode, int>;
using Weighted = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.StaticWeightedSuccessors<
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedTopology,
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode,
    DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
        DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode, int>,
    int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Dijkstra is the priority-queue contract's first consumer: the relaxation loop asks only for the
// lowest-priority candidate, so every witness of IPriorityQueue must give the same distances. A
// random graph with duplicate pushes (many relaxations per vertex) exercises the stale-entry skip
// under each store; the binary heap the frontier-free overload uses is the reference.
public sealed partial class ShortestPathFrontierTests
{
    private const int VertexCount = 60;
    private const int EdgeCount = 400;
    private const int MaxWeight = 20;
    private const int Seed = 2026;
    private const int QuaternaryArity = 4;

    [Fact]
    public void Dijkstra_EveryFrontierWitness_GivesTheBinaryHeapsDistances()
    {
        var (source, weighted) = RandomGraph();
        var expected = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int>(weighted, source);

        AssertAgrees(expected, weighted, source, new Heap<Candidate, Order>());
        AssertAgrees(expected, weighted, source, new HeapByTopology<Candidate, Order>());
        AssertAgrees(expected, weighted, source, new PairingHeap<Candidate, Order>());
        AssertAgrees(expected, weighted, source, new BucketQueue<Candidate, Order, PriorityBucketKey<WeightedNode>>());
        AssertAgrees(expected, weighted, source, new DaryHeap<Candidate, Order, BinaryHeapIndex, GrowableIndexedBuffer<Candidate>>(new BinaryHeapIndex(), new()));
        AssertAgrees(
            expected, weighted, source, new DaryHeap<Candidate, Order, DaryHeapIndex, GrowableIndexedBuffer<Candidate>>(new DaryHeapIndex(QuaternaryArity), new()));
    }

    // A heap over a caller-provided array is a reusable workspace: one run drains it, so the next run
    // starts from the same empty frontier and the same array, and allocates no frontier storage. A run
    // pushes at most once for the source and once per relaxation, so one slot per edge plus one suffices.
    [Fact]
    public void Dijkstra_FixedBufferFrontier_IsReusableAcrossRuns()
    {
        var (source, weighted) = RandomGraph();
        var expected = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int>(weighted, source);
        var frontier = new DaryHeap<Candidate, Order, DaryHeapIndex, FixedIndexedBuffer<Candidate>>(
            new DaryHeapIndex(QuaternaryArity), new FixedIndexedBuffer<Candidate>(new Candidate[EdgeCount + 1]));

        AssertAgrees(expected, weighted, source, frontier);
        AssertAgrees(expected, weighted, source, frontier);
    }

    [Fact]
    public void Dijkstra_FrontierAlreadyHoldingCandidates_Throws()
    {
        var (source, weighted) = RandomGraph();
        var frontier = new Heap<Candidate, Order>();
        frontier.Push((source, 0));

        Assert.Throws<ArgumentException>(
            () => ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int, Heap<Candidate, Order>>(
                weighted, source, frontier));
    }

    // The frontier is the same axis for A*: its window is the heuristic, not the store, so every
    // witness of IPriorityQueue must answer the binary heap's distance. Each witness is its own fact,
    // computed over a fresh graph of the same seed.
    [Fact]
    public void AStar_BinaryHeapFrontier_GivesTheBinaryHeapsDistance() =>
        Assert.Equal(AStarDistanceThrough(new Heap<Candidate, Order>()), AStarDistanceThroughDefaultHeap());

    [Fact]
    public void AStar_DaryHeapFrontier_GivesTheBinaryHeapsDistance() =>
        Assert.Equal(
            AStarDistanceThroughDefaultHeap(),
            AStarDistanceThrough(new DaryHeap<Candidate, Order, DaryHeapIndex, GrowableIndexedBuffer<Candidate>>(new DaryHeapIndex(QuaternaryArity), new())));

    private static int? AStarDistanceThroughDefaultHeap() =>
        AStarDistanceThrough(new Heap<Candidate, Order>());

    private static int? AStarDistanceThrough<TFrontier>(TFrontier frontier)
        where TFrontier : class, IPriorityQueue<Candidate, Order>
    {
        var (source, weighted) = RandomGraph();
        var distances = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int>(weighted, source);
        var target = distances.Keys.First(node => !ReferenceEquals(node, source));

        return ShortestPath.AStar<
            Weighted, WeightedNode, Edges, int, ZeroHeuristic<WeightedNode, int>, TFrontier>(
            weighted, source, target, frontier);
    }

    [Fact]
    public void AStar_FrontierAlreadyHoldingCandidates_Throws()
    {
        var (source, weighted) = RandomGraph();
        var frontier = new Heap<Candidate, Order>();
        frontier.Push((source, 0));

        Assert.Throws<ArgumentException>(
            () => ShortestPath.AStar<
                Weighted, WeightedNode, Edges, int, ZeroHeuristic<WeightedNode, int>, Heap<Candidate, Order>>(
                weighted, source, source, frontier));
    }

    // The frontier and the predecessor map are independent axes: composing both gives the chosen
    // store's distances and the path the distances only measure.
    [Fact]
    public void Dijkstra_WithAFrontierAndPredecessors_RecordsThePath()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distances = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int, Heap<Candidate, Order>>(
            default, a, new FrontierAndPredecessors<WeightedNode, int, Heap<Candidate, Order>>(
                new Heap<Candidate, Order>(), predecessors));

        Assert.Equal(4, distances[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(a, predecessors[b]);
    }

    [Fact]
    public void AStar_WithAFrontierAndPredecessors_RecordsThePathToTheTarget()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distance = ShortestPath.AStar<
            Weighted, WeightedNode, Edges, int, ZeroHeuristic<WeightedNode, int>, Heap<Candidate, Order>>(
            default, a, d, new FrontierAndPredecessors<WeightedNode, int, Heap<Candidate, Order>>(
                new Heap<Candidate, Order>(), predecessors));

        Assert.Equal(4, distance);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(a, predecessors[b]);
    }

    [Fact]
    public void TheCombinedOverloads_RefuseAPreloadedFrontier()
    {
        var (a, _, _, d) = WeightedGraphs.SampleGraph();
        var frontier = new Heap<Candidate, Order>();
        frontier.Push((a, 0));
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var search = new FrontierAndPredecessors<WeightedNode, int, Heap<Candidate, Order>>(frontier, predecessors);

        Assert.Throws<ArgumentException>(
            () => ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int, Heap<Candidate, Order>>(
                default, a, search));
        Assert.Throws<ArgumentException>(
            () => ShortestPath.AStar<
                Weighted, WeightedNode, Edges, int, ZeroHeuristic<WeightedNode, int>, Heap<Candidate, Order>>(
                default, a, d, search));
    }

    // The topology shape takes the frontier too: the same witness, through the static weighted
    // successor adapter, answering the same distances and recording the same path.
    [Fact]
    public void Dijkstra_TopologyShape_WithAFrontier_AnswersTheDistances()
    {
        var (a, _, _, d) = WeightedGraphs.SampleGraph();

        var distances = ShortestPath.Dijkstra<WeightedNode, WeightedTopology, Edges, int, Heap<Candidate, Order>>(
            a, new Heap<Candidate, Order>());

        Assert.Equal(4, distances[d]);
    }

    [Fact]
    public void Dijkstra_TopologyShape_WithAFrontierAndPredecessors_RecordsThePath()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distances = ShortestPath.Dijkstra<WeightedNode, WeightedTopology, Edges, int, Heap<Candidate, Order>>(
            a, new FrontierAndPredecessors<WeightedNode, int, Heap<Candidate, Order>>(
                new Heap<Candidate, Order>(), predecessors));

        Assert.Equal(4, distances[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(a, predecessors[b]);
    }

    [Fact]
    public void AStar_TopologyShape_WithAFrontierAndPredecessors_RecordsThePathToTheTarget()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distance = ShortestPath.AStar<
            WeightedNode, WeightedTopology, Edges, int, ZeroHeuristic<WeightedNode, int>, Heap<Candidate, Order>>(
            a, d, new FrontierAndPredecessors<WeightedNode, int, Heap<Candidate, Order>>(
                new Heap<Candidate, Order>(), predecessors));

        Assert.Equal(4, distance);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(a, predecessors[b]);
    }

    private static void AssertAgrees<TFrontier>(
        Dictionary<WeightedNode, int> expected, Weighted weighted, WeightedNode source, TFrontier frontier)
        where TFrontier : class, IPriorityQueue<Candidate, Order>
    {
        var distances = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int, TFrontier>(weighted, source, frontier);

        Assert.Equal(expected.OrderBy(pair => pair.Key.Name), distances.OrderBy(pair => pair.Key.Name));
        Assert.Equal(0, frontier.Count);
    }

    private static (WeightedNode Source, Weighted Weighted) RandomGraph()
    {
        var random = new Random(Seed);
        var nodes = Enumerable.Range(0, VertexCount).Select(index => new WeightedNode($"v{index}")).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            var from = nodes[random.Next(VertexCount)];
            var to = nodes[random.Next(VertexCount)];
            from.Edges.Add((random.Next(MaxWeight + 1), to));
        }

        return (nodes[0], default);
    }
}
