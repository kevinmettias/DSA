namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// What waits in a circle never finishes, so a deadlock is a cycle in who waits for whom.
/// <summary>Deadlock detection as the absence of a topological ordering of the wait-for graph.</summary>
public static class DeadlockDetection
{
    /// <summary>Says whether a cycle exists in the wait-for graph, indicating deadlock.</summary>
    /// <param name="nodeCount">The number of processes/resources.</param>
    /// <param name="edges">Directed wait-for edges (from, to).</param>
    /// <returns>True when a cycle exists.</returns>
    public static bool HasDeadlock(int nodeCount, IReadOnlyList<(int From, int To)> edges) => TopologicalSort.HasCycle(nodeCount, edges);
}
