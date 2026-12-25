using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Connectivity;
using DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;

namespace DSAExperimentation.Tests.Relations.Graphs.MinimumSpanningTrees;

// Kruskal with its partition a strategy accepts the same edges in the same order whatever implements the disjoint
// sets, and over either integer representation of the graph; disjoint sets of the wrong size are refused.
public sealed partial class KruskalPartitionTests
{
    private const int VertexCount = 30;
    private const int Seed = 2026;

    [Fact]
    public void KruskalDense_EveryPartition_AcceptsTheStandardEdges()
    {
        var edges = RandomUndirected();
        var graph = new CompressedWeightedSuccessors<int>(new CompressedWeightedGraph<int>(VertexCount, edges));
        var vertices = new DenseRangeVertices(VertexCount);
        var standard = MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(graph, vertices);

        Assert.All(
            [
                Kruskal(graph, vertices, new ReachabilityPartition(VertexCount)),
                Kruskal(graph, vertices, new UnionFindForest<LinkBySize, PathHalving>(VertexCount)),
                Kruskal(graph, vertices, new UnionFindForest<LinkNaively, NoCompression>(VertexCount)),
                Kruskal(graph, vertices, new QuickFind(VertexCount)),
            ],
            accepted => Assert.Equal(standard, accepted));
    }

    [Fact]
    public void KruskalDense_OverTheAdjacencyArray_AcceptsTheCompressedGraphsEdges()
    {
        var edges = RandomUndirected();
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        foreach (var (from, to, weight) in edges)
        {
            adjacency[from].Add((weight, to));
        }

        var vertices = new DenseRangeVertices(VertexCount);

        Assert.Equal(
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
                new(new CompressedWeightedGraph<int>(VertexCount, edges)), vertices),
            MinimumSpanningTree.KruskalDense<WeightedAdjacencyArray<int>, DenseRangeVertices, int, ListEdges<int, int>, int>(new(adjacency), vertices));
    }

    [Fact]
    public void KruskalDense_DisjointSetsOfTheWrongSize_AreRefused() =>
        Assert.Throws<ArgumentException>(() => Kruskal(
            new CompressedWeightedSuccessors<int>(new CompressedWeightedGraph<int>(VertexCount, [])),
            new DenseRangeVertices(VertexCount),
            new QuickFind(VertexCount - 1)));

    private static List<(int A, int B, int Weight)> Kruskal<TSets>(CompressedWeightedSuccessors<int> graph, DenseRangeVertices vertices, TSets sets)
        where TSets : DSAExperimentation.Relations.Equivalences.IDisjointSets =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, TSets>(graph, vertices, sets);

    // A connected-ish random undirected graph: each edge given both ways with one weight.
    private static List<(int From, int To, int Weight)> RandomUndirected()
    {
        var random = new Random(Seed);
        var edges = new List<(int From, int To, int Weight)>();

        for (var edge = 0; edge < VertexCount * 3; edge++)
        {
            var (from, to, weight) = (random.Next(VertexCount), random.Next(VertexCount), random.Next(1, 50));
            edges.Add((from, to, weight));
            edges.Add((to, from, weight));
        }

        return edges;
    }
}
