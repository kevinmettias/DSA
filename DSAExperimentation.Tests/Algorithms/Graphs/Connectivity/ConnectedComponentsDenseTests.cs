using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Counting components over a dense universe shares one bit-packed visited set across every walk; on random
// undirected graphs spanning several 64-bit words, from isolated vertices to a few large components, it
// must count what the hashed universe overload counts, under either walk order.
public sealed class ConnectedComponentsDenseTests
{
    private const int VertexCount = 150;
    private const int GraphCount = 30;
    private const int MaxEdges = 200;
    private const int Seed = 2026;

    [Fact]
    public void CountDense_RandomUndirectedGraphs_CountsAsTheHashedOverload()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomUndirected(random));

            Assert.Equal(
                ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>>(successors, universe),
                ConnectedComponents.CountDense<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>>(successors, universe));
            Assert.Equal(
                ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, BreadthFirstReduceOrder<int>>(successors, universe),
                ConnectedComponents.CountDense<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, BreadthFirstReduceOrder<int>>(successors, universe));
        }
    }

    private static List<int>[] RandomUndirected(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(MaxEdges); edge > 0; edge--)
        {
            var (a, b) = (random.Next(VertexCount), random.Next(VertexCount));
            adjacency[a].Add(b);
            adjacency[b].Add(a);
        }

        return adjacency;
    }

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
