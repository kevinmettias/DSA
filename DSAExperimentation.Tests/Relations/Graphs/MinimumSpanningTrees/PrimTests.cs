using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;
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
using IntGraph = DSAExperimentation.Relations.Graphs.Adjacency.WeightedAdjacencyArray<int>;

namespace DSAExperimentation.Tests.Relations.Graphs.MinimumSpanningTrees;

// Prim and Boruvka against Kruskal, the strategy they are alternatives to: on random undirected graphs, connected or
// not, with tied weights, both forests have the same edge count and the same total weight (ties may pick
// different edges), and every edge they return is a real edge of the graph at its real weight, with no
// cycle among them. The frontier is a dimension of its own (program S, S7): a caller-supplied
// IndexedHeap, reused across graphs, and a ComposedIndexedHeap over hashed maps each grow a forest that holds
// to the same, and a frontier already holding a key is refused.
public sealed class PrimTests
{
    private const int VertexCount = 25;
    private const int GraphCount = 60;
    private const int MaxEdges = 50;
    private const int MaxWeight = 6;
    private const int Seed = 2026;

    [Fact]
    public void Prim_RandomUndirectedGraphs_MatchesKruskalsCountAndWeightWithValidAcyclicEdges()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomUndirected(random);
            var weighted = new IntGraph(adjacency);

            var prim = MinimumSpanningTree.Prim<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe);
            var kruskal = MinimumSpanningTree.Kruskal<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe);

            AssertSpansLikeKruskal(adjacency, kruskal, prim);
        }
    }

    [Fact]
    public void Boruvka_RandomUndirectedGraphs_MatchesKruskalsCountAndWeightWithValidAcyclicEdges()
    {
        var random = new Random(Seed + 2);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomUndirected(random);
            var weighted = new IntGraph(adjacency);

            AssertSpansLikeKruskal(
                adjacency,
                MinimumSpanningTree.Kruskal<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe),
                MinimumSpanningTree.Boruvka<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe));
        }
    }

    [Fact]
    public void Prim_EveryIndexedFrontier_MatchesKruskalsCountAndWeightWithValidAcyclicEdges()
    {
        var random = new Random(Seed + 1);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);
        var reused = new IndexedHeap<int, MinHeapOrder<int>>(VertexCount);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomUndirected(random);
            var weighted = new IntGraph(adjacency);
            var kruskal = MinimumSpanningTree.Kruskal<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe);

            AssertSpansLikeKruskal(adjacency, kruskal, PrimThrough(weighted, universe, reused));
            AssertSpansLikeKruskal(adjacency, kruskal, PrimThrough(weighted, universe, new HashedFrontier(default, new(), new())));
            Assert.Equal(0, reused.Count);
        }
    }

    [Fact]
    public void Prim_FrontierAlreadyHoldingAKey_IsRefused()
    {
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);
        var frontier = new IndexedHeap<int, MinHeapOrder<int>>(VertexCount);
        frontier.Push(0, 1);

        Assert.Throws<ArgumentException>(() => PrimThrough(new IntGraph(RandomUndirected(new Random(Seed))), universe, frontier));
    }

    private static List<(int A, int B, int Weight)> PrimThrough<TFrontier>(IntGraph weighted, ArrayVertices<int> universe, TFrontier frontier)
        where TFrontier : class, IIndexedPriorityQueue<int, int, MinHeapOrder<int>> =>
        MinimumSpanningTree.Prim<IntGraph, ArrayVertices<int>, int, IntEdges, int, TFrontier>(weighted, universe, frontier);

    private static void AssertSpansLikeKruskal(
        List<(int Weight, int Target)>[] adjacency, List<(int A, int B, int Weight)> kruskal, List<(int A, int B, int Weight)> prim)
    {
        Assert.Equal(kruskal.Count, prim.Count);
        Assert.Equal(kruskal.Sum(edge => edge.Weight), prim.Sum(edge => edge.Weight));
        Assert.All(prim, edge => Assert.Contains((edge.Weight, edge.B), adjacency[edge.A]));
        AssertAcyclic(prim);
    }

    // Kruskal over a dense universe unions by index in an array disjoint set; it sorts the same candidates
    // the same way as the keyed form, so it must accept exactly the same edges in the same order.
    [Fact]
    public void KruskalDense_RandomUndirectedGraphs_AcceptsTheKeyedFormsEdges()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var weighted = new IntGraph(RandomUndirected(random));

            Assert.Equal(
                MinimumSpanningTree.Kruskal<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe),
                MinimumSpanningTree.KruskalDense<IntGraph, ArrayVertices<int>, int, IntEdges, int>(weighted, universe));
        }
    }

    [Fact]
    public void Prim_EmptyAndEdgelessGraphs_SpanWithNoEdges()
    {
        var edgeless = new List<(int Weight, int Target)>[3];
        for (var vertex = 0; vertex < edgeless.Length; vertex++)
        {
            edgeless[vertex] = [];
        }

        Assert.Empty(MinimumSpanningTree.Prim<IntGraph, ArrayVertices<int>, int, IntEdges, int>(
            new IntGraph(edgeless), new ArrayVertices<int>([0, 1, 2])));
        Assert.Empty(MinimumSpanningTree.Prim<IntGraph, ArrayVertices<int>, int, IntEdges, int>(
            new IntGraph([]), new ArrayVertices<int>([])));
    }

    private static void AssertAcyclic(List<(int A, int B, int Weight)> edges)
    {
        var parent = Enumerable.Range(0, VertexCount).ToArray();
        int Find(int vertex) => parent[vertex] == vertex ? vertex : parent[vertex] = Find(parent[vertex]);

        foreach (var (a, b, _) in edges)
        {
            var (rootA, rootB) = (Find(a), Find(b));
            Assert.NotEqual(rootA, rootB);
            parent[rootA] = rootB;
        }
    }

    // Sparse enough that some graphs fall into several components; parallel edges and ties included.
    private static List<(int Weight, int Target)>[] RandomUndirected(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = random.Next(MaxEdges); edge > 0; edge--)
        {
            var (a, b, weight) = (random.Next(VertexCount), random.Next(VertexCount), random.Next(1, MaxWeight + 1));
            if (a == b)
            {
                continue;
            }

            adjacency[a].Add((weight, b));
            adjacency[b].Add((weight, a));
        }

        return adjacency;
    }
}
