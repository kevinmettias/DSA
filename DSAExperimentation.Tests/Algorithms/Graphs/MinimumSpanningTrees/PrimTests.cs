using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;

using IntEdges = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.MinimumSpanningTrees;

// Prim against Kruskal, the strategy it is an alternative to: on random undirected graphs, connected or
// not, with tied weights, both forests have the same edge count and the same total weight (ties may pick
// different edges), and every edge Prim returns is a real edge of the graph at its real weight, with no
// cycle among them.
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

            Assert.Equal(kruskal.Count, prim.Count);
            Assert.Equal(kruskal.Sum(edge => edge.Weight), prim.Sum(edge => edge.Weight));
            Assert.All(prim, edge => Assert.Contains((edge.Weight, edge.B), adjacency[edge.A]));
            AssertAcyclic(prim);
        }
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

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
