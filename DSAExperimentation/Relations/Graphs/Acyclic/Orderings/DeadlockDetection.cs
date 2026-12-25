using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;
using DSAExperimentation.Relations.Graphs.Adjacency;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// What waits in a circle never finishes, so a deadlock is a cycle in who waits for whom. A graph has no cycle exactly when
// it has a topological ordering, so the sort answers the question and nothing here looks for a cycle again.
/// <summary>Deadlock detection as the absence of a topological ordering of the wait-for graph.</summary>
public static class DeadlockDetection
{
    /// <summary>Says whether a cycle exists in the wait-for graph, indicating deadlock.</summary>
    /// <param name="nodeCount">The number of processes/resources.</param>
    /// <param name="edges">Directed wait-for edges (from, to).</param>
    /// <returns>True when a cycle exists.</returns>
    public static bool HasDeadlock(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var ordered = TopologicalSort.TrySort<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(
            CompressedSuccessors.Of(nodeCount, edges), new DenseRangeVertices(nodeCount), out _);

        return !ordered;
    }
}
