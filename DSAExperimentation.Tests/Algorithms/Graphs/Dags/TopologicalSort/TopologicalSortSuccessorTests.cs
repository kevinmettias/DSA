using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort.TopologicalSort;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.TopologicalSort;

// TopologicalSort's one body over the successor chain (ARCHITECTURE.md §3.2), reached with integer vertices
// and no node objects. Kahn's FIFO release order is fixed, so the expected orderings are exact: the
// sources in universe order, then each vertex as its last parent is taken. A cycle is still found at run
// time, since the sort asks only for the graph tier, and leaves out exactly the vertices it blocks.
public sealed class TopologicalSortSuccessorTests
{
    [Fact]
    public void TrySort_Dag_OrdersSourcesFirstThenEachVertexAfterItsLastParent()
    {
        var sorted = TrySort(Directed(5, (0, 1), (0, 2), (1, 3), (2, 3)), out var ordering);

        Assert.True(sorted);
        Assert.Equal([0, 4, 1, 2, 3], ordering);
    }

    [Fact]
    public void TrySort_Cycle_ReturnsFalseWithOnlyTheUnblockedVertices()
    {
        var sorted = TrySort(Directed(4, (0, 1), (1, 2), (2, 0), (3, 0)), out var ordering);

        Assert.False(sorted);
        Assert.Equal([3], ordering);
    }

    [Fact]
    public void TrySort_EmptyUniverse_SucceedsWithNoVertices()
    {
        Assert.True(TrySort(Directed(0), out var ordering));
        Assert.Empty(ordering);
    }

    private static bool TrySort(List<int>[] adjacency, out List<int> ordering)
        => TopologicalSortOperations.TrySort<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(
            new IntSuccessors(adjacency), new ArrayVertices<int>([.. Enumerable.Range(0, adjacency.Length)]), out ordering);

    private static List<int>[] Directed(int vertexCount, params (int From, int To)[] edges)
    {
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<int>()).ToArray();

        foreach (var (from, to) in edges)
        {
            adjacency[from].Add(to);
        }

        return adjacency;
    }

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
