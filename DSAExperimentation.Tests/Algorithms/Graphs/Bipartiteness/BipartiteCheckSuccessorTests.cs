using DSAExperimentation.Algorithms.Graphs.Bipartiteness;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Bipartiteness;

// BipartiteCheck's one body over the successor chain (ARCHITECTURE.md §3.2), reached with integer vertices
// and no node objects: an even cycle is bipartite, an odd cycle is not, an odd cycle in a component no edge
// joins to the first is still found, and an empty universe is bipartite.
public sealed class BipartiteCheckSuccessorTests
{
    [Fact]
    public void IsBipartite_EvenCycle_IsTrue()
        => Assert.True(IsBipartite(Undirected(4, (0, 1), (1, 2), (2, 3), (3, 0))));

    [Fact]
    public void IsBipartite_OddCycle_IsFalse()
        => Assert.False(IsBipartite(Undirected(3, (0, 1), (1, 2), (2, 0))));

    [Fact]
    public void IsBipartite_OddCycleInASecondComponent_IsFalse()
        => Assert.False(IsBipartite(Undirected(5, (0, 1), (2, 3), (3, 4), (4, 2))));

    [Fact]
    public void IsBipartite_EmptyUniverse_IsTrue()
        => Assert.True(IsBipartite(Undirected(0)));

    private static bool IsBipartite(List<int>[] adjacency)
        => BipartiteCheck.IsBipartite<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(
            new IntSuccessors(adjacency), new ArrayVertices<int>([.. Enumerable.Range(0, adjacency.Length)]));

    private static List<int>[] Undirected(int vertexCount, params (int A, int B)[] edges)
    {
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<int>()).ToArray();

        foreach (var (a, b) in edges)
        {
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
