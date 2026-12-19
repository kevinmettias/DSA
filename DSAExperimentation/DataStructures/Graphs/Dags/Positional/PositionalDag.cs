using DSAExperimentation.Algorithms.Graphs.TopologicalSort;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Positional;

// A positional graph proved acyclic (program S; the DAG-derived arm of the right-to-left binary tree experiment):
// the general graph's representation unchanged, with acyclicity checked once, when the DAG is made, by the
// library's own topological sort over the graph's successors - Kahn's peeling, whose leftover in-degree is the
// cycle. What the guarantee buys is downstream: a DAG-tier engine skips the recursion-stack check the graph tier
// keeps, and a tree configured from the DAG skips the reachability walk a tree configured from a bare graph must
// make. Shared descendants stay allowed; that is the DAG's difference from a tree. The sort is the one
// upward reference this file makes, sanctioned in LayeringTests' allow-list (ARCHITECTURE 17.6a): composing
// the library's Kahn peeling rather than carrying a second acyclicity check beside it.
// Realization (ARCHITECTURE.md §21.7): validated at construction; the wrapped PositionalGraph exposes no
// mutation, so the acyclicity check lasts for the DAG's lifetime.
/// <summary>A positional graph checked when it is made to have no cycle.</summary>
public sealed class PositionalDag
{
    private const string CycleMessage = "A DAG has no cycle, and these edges close one.";

    /// <summary>The graph, known to be acyclic.</summary>
    public PositionalGraph Graph { get; }

    /// <summary>Checks that a positional graph has no cycle and keeps it as a DAG.</summary>
    /// <param name="graph">The graph.</param>
    /// <exception cref="ArgumentException">The graph has a cycle.</exception>
    public PositionalDag(PositionalGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        RequireAcyclic(graph);
        Graph = graph;
    }

    // Refuses the graph when the topological sort leaves a vertex unordered, which only a cycle does.
    private static void RequireAcyclic(PositionalGraph graph)
    {
        var successors = new PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>(graph);
        var vertices = new PositionalGraphVertices(graph);
        var ordered = TopologicalSort.TrySort<
            PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalGraphVertices, int, PositionalChildren>(
            successors, vertices, out _);

        if (!ordered)
        {
            throw new ArgumentException(CycleMessage, nameof(graph));
        }
    }
}
