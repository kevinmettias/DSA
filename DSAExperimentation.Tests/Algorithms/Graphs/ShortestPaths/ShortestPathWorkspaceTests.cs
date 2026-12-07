using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Dijkstra's workspace overload (round 8, H3): one frontier and one set of stamped maps, allocated once,
// serve a search from every vertex of a graph, cleared in O(1) between searches. Each search's distances
// equal the allocating overload's, each recorded predecessor lies on a shortest path, and a frontier that
// does not start empty is refused, as the workspace rule requires.
public sealed class ShortestPathWorkspaceTests
{
    private const int VertexCount = 30;
    private const int EdgeCount = 90;
    private const int MaxWeight = 9;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void OneWorkspace_ServesASearchFromEveryVertex()
    {
        var adjacency = RandomGraph(new Random(Seed));
        var graph = new IntGraph(adjacency);
        var frontier = new Heap<(int Node, int Priority), ByPriorityOrder<int, int>>();
        var distances = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);
        var settled = new StampedDenseVertexSet<int, ArrayVertices<int>>(Universe);
        var predecessors = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);

        for (var source = 0; source < VertexCount; source++)
        {
            distances.Clear();
            settled.Clear();
            predecessors.Clear();

            ShortestPath.Dijkstra<IntGraph, int, IntEdges, int,
                Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>,
                StampedDenseVertexSet<int, ArrayVertices<int>>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>>(graph, source, frontier, distances, settled, predecessors);

            var expected = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, source);

            Assert.Equal(0, frontier.Count);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(expected.TryGetValue(vertex, out var want), distances.TryGetValue(vertex, out var got));
                Assert.Equal(want, got);

                if (vertex != source && distances.TryGetValue(vertex, out var distance))
                {
                    Assert.True(predecessors.TryGetValue(vertex, out var predecessor));
                    Assert.True(distances.TryGetValue(predecessor, out var before));
                    Assert.Contains(adjacency[predecessor], edge => edge.Target == vertex && before + edge.Weight == distance);
                }
            }
        }
    }

    [Fact]
    public void AFrontierThatIsNotEmpty_IsRefused()
    {
        var frontier = new Heap<(int Node, int Priority), ByPriorityOrder<int, int>>();
        frontier.Push((0, 0));

        Assert.Throws<ArgumentException>(() => ShortestPath.Dijkstra<IntGraph, int, IntEdges, int,
            Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
            HashVertexMap<int, int>, HashVertexSet<int>, DiscardingVertexSink<int, int>>(
            new IntGraph([[]]), 0, frontier, new(), new(), default));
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
