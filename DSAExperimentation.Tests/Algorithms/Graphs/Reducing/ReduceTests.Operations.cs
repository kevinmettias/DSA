using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing;

// The graph reduce's operation counts on its successor relation (the review's complexity contracts):
// every reached vertex's successors are fetched once, even when edges repeat or close a cycle, and no
// unreachable vertex is fetched. A mutant that expands a vertex again on a repeated edge fails here
// while the visited count stays right.
public sealed partial class ReduceTests
{
    [Fact]
    public void Graph_DepthFirst_FetchesSuccessorsOncePerReachedVertex()
    {
        var calls = new CallCount();
        var successors = new CountingSuccessors([[1, 2], [3], [3], [0]], calls);

        var visited = Reduce.Graph<
            CountingSuccessors, int, OffsetChildren,
            DepthFirstReduceOrder<int>, CountVertices, int, HashVertexSet<int>>(successors, 0, 0, new HashVertexSet<int>());

        Assert.Equal(4, visited);
        Assert.Equal(4, calls.Count);
    }

    [Fact]
    public void Graph_BreadthFirst_FetchesSuccessorsOncePerReachedVertex()
    {
        var calls = new CallCount();
        var successors = new CountingSuccessors([[1, 2], [3], [3], [0]], calls);

        var visited = Reduce.Graph<
            CountingSuccessors, int, OffsetChildren,
            BreadthFirstReduceOrder<int>, CountVertices, int, HashVertexSet<int>>(successors, 0, 0, new HashVertexSet<int>());

        Assert.Equal(4, visited);
        Assert.Equal(4, calls.Count);
    }

    [Fact]
    public void Graph_UnreachableVertex_IsNeverFetched()
    {
        var calls = new CallCount();
        var successors = new CountingSuccessors([[1], [0], [], []], calls);

        var visited = Reduce.Graph<
            CountingSuccessors, int, OffsetChildren,
            DepthFirstReduceOrder<int>, CountVertices, int, HashVertexSet<int>>(successors, 0, 0, new HashVertexSet<int>());

        Assert.Equal(2, visited);
        Assert.Equal(2, calls.Count);
    }

    private sealed class CallCount
    {
        public int Count { get; set; }
    }

    private readonly struct CountingSuccessors(int[][] adjacency, CallCount calls) : ISuccessors<int, OffsetChildren>
    {
        public OffsetChildren Successors(int vertex)
        {
            calls.Count++;
            var targets = adjacency[vertex];

            return new OffsetChildren(targets, 0, targets.Length);
        }
    }

    private readonly struct CountVertices : IReduceAlgebra<int, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, int node, int depth) => state + 1;
    }
}
