using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

using HashedFrontier = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.ComposedIndexedHeap<
    int, int, DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.BinaryHeapIndex,
    DSAExperimentation.Products.Sequences.Arrays.GrowableIndexedBuffer<(int Key, int Priority)>,
    DSAExperimentation.Relations.Graphs.Properties.HashVertexMap<int, int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.HoleSift>;
using IntEdges = DSAExperimentation.Relations.Graphs.ListEdges<int, int>;
using StampedFrontier = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.ComposedIndexedHeap<
    int, int, DSAExperimentation.Relations.Orders.PriorityQueues.MinHeapOrder<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.BinaryHeapIndex,
    DSAExperimentation.Products.Sequences.Arrays.GrowableIndexedBuffer<(int Key, int Priority)>,
    DSAExperimentation.Relations.Graphs.Properties.StampedDenseVertexMap<int, int, DSAExperimentation.Tests.Relations.Graphs.Fixtures.ArrayVertices<int>>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.SwapSift>;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

// Decrease-key Dijkstra with its frontier as a dimension (program S, S7). On random directed graphs, zero
// weights and ties included, every IIndexedPriorityQueue keyed by the universe's index - IndexedHeap, and
// ComposedIndexedHeap over hashed and over stamped dense maps - gives the distances the lazy Dijkstra gives,
// an independent search with a stale-entry skip and no decrease-key, as does the closed form over a fresh
// IndexedHeap; distances are unique, so the order equal priorities pop in cannot matter. A frontier the
// search leaves empty is reused for every source of a graph, and one already holding a key is refused.
public sealed partial class DecreaseKeyFrontierTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 40;
    private const int EdgeCount = 90;
    private const int MaxWeight = 9;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void EveryIndexedFrontier_GivesTheLazyDijkstrasDistances()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var (weighted, source) = (new IntGraph(RandomGraph(random)), random.Next(VertexCount));
            var expected = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(weighted, source);

            AssertSameDistances(expected, ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, Universe, source));
            AssertSameDistances(expected, Search(weighted, source, new IndexedHeap<int, MinHeapOrder<int>>(VertexCount)));
            AssertSameDistances(expected, Search(weighted, source, new HashedFrontier(default, new(), new())));
            AssertSameDistances(expected, Search(weighted, source, new StampedFrontier(default, new(), new(Universe))));
        }
    }

    [Fact]
    public void AFrontierLeftEmpty_IsReusedForEverySource()
    {
        var weighted = new IntGraph(RandomGraph(new Random(Seed + 1)));
        var indexed = new IndexedHeap<int, MinHeapOrder<int>>(VertexCount);
        var stamped = new StampedFrontier(default, new(), new(Universe));

        for (var source = 0; source < VertexCount; source++)
        {
            var expected = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(weighted, source);

            AssertSameDistances(expected, Search(weighted, source, indexed));
            AssertSameDistances(expected, Search(weighted, source, stamped));
            Assert.Equal(0, indexed.Count);
            Assert.Equal(0, stamped.Count);
        }
    }

    [Fact]
    public void AFrontierAlreadyHoldingAKey_IsRefused()
    {
        var weighted = new IntGraph(RandomGraph(new Random(Seed + 2)));
        var frontier = new HashedFrontier(default, new(), new());
        frontier.Push(1, 0);

        Assert.Throws<ArgumentException>(() => Search(weighted, 0, frontier));
    }

    private static DenseVertexMap<int, int, ArrayVertices<int>> Search<TFrontier>(IntGraph weighted, int source, TFrontier frontier)
        where TFrontier : class, IIndexedPriorityQueue<int, int, MinHeapOrder<int>> =>
        ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int, TFrontier>(weighted, Universe, source, frontier);

    private static void AssertSameDistances(Dictionary<int, int> expected, DenseVertexMap<int, int, ArrayVertices<int>> actual)
    {
        for (var vertex = 0; vertex < VertexCount; vertex++)
        {
            Assert.Equal(expected.TryGetValue(vertex, out var expectedDistance), actual.TryGetValue(vertex, out var actualDistance));
            Assert.Equal(expectedDistance, actualDistance);
        }
    }

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
