using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;

using StampedVisited = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexSet<
    int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Counting components with the caller's visited set (round 9, I2): one stamped set, allocated once,
// serves every random undirected graph, cleared in O(1) between runs, and each count is the hashed
// overload's. The set accumulates, as Reduce.Graph's does: a vertex already in it counts as walked, so
// the component it belongs to is not counted, and on return every vertex is in it.
public sealed class ConnectedComponentsWorkspaceTests
{
    private const int VertexCount = 150;
    private const int GraphCount = 30;
    private const int MaxEdges = 200;
    private const int Seed = 2026;

    [Fact]
    public void OneVisitedSet_ServesEveryGraph()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);
        var visited = new StampedVisited(universe);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomUndirected(random));
            visited.Clear();

            Assert.Equal(
                ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>>(successors, universe),
                ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>, StampedVisited>(
                    successors, universe, visited));
            Assert.All(Enumerable.Range(0, VertexCount), vertex => Assert.True(visited.Contains(vertex)));
        }
    }

    // Three components - the path 0-1-2, the edge 3-4, the lone 5 - with the path's vertices already
    // walked: only the other two are counted.
    [Fact]
    public void VerticesAlreadyVisited_AreNeitherCountedNorEntered()
    {
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, 6)]);
        var successors = new IntSuccessors([[1], [0, 2], [1], [4], [3], []]);
        var visited = new StampedVisited(universe);
        visited.Add(0);
        visited.Add(1);
        visited.Add(2);

        Assert.Equal(2, ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>, StampedVisited>(
            successors, universe, visited));

        visited.Clear();
        Assert.Equal(3, ConnectedComponents.Count<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, DepthFirstReduceOrder<int>, StampedVisited>(
            successors, universe, visited));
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
