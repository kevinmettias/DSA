using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using ReversedPositionalChildren = DSAExperimentation.DataStructures.Graphs.ReversedChildren<int, DSAExperimentation.DataStructures.Graphs.Positional.PositionalChildren>;

namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A general positional graph configured as a right-to-left binary tree (program S; the fully configurable arm):
// the graph's topology bound to a tree and its arity to two, both checked when the configuration is made, and
// its order bound to ReverseChildOrder - while every read still goes through the general machinery: the
// compressed edge runs, the reversing view over them, and a position scan for each slot. C# cannot make the
// graph's successor witness implement IRightToLeftBinaryTree for these bindings alone, so this struct declares
// the contract and forwards; the forwarding is part of the arm's cost (ARCHITECTURE 21.10).
// Realization (ARCHITECTURE.md §21.7): validated at configuration; the wrapped graph exposes no mutation,
// so the tree-shape check lasts for the configuration's lifetime.
/// <summary>A positional graph checked to be a binary tree, stating IRightToLeftBinaryTree over its general machinery.</summary>
public readonly struct PositionalGraphAsRightToLeftBinaryTree
    : IRightToLeftBinaryTree<int, ReversedPositionalChildren, PositionalSlots>
{
    private readonly PositionalGraph _graph;
    private readonly PositionalGraphSuccessors<ReverseChildOrder<int, PositionalChildren>, ReversedPositionalChildren> _successors;

    /// <summary>The vertex no edge reaches.</summary>
    public int Root { get; }

    /// <summary>Configures a positional graph as a right-to-left binary tree, after checking that it is a binary tree.</summary>
    /// <param name="graph">The graph.</param>
    /// <exception cref="ArgumentException">A vertex has a child at a position other than 0 or 1, or the graph is not a rooted tree.</exception>
    public PositionalGraphAsRightToLeftBinaryTree(PositionalGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var edges = PositionalBinaryEdges.Of(graph, nameof(graph));
        Root = TreeShapeCheck.RootOf(graph.VertexCount, edges);
        _graph = graph;
        _successors = new(graph);
    }

    /// <inheritdoc/>
    public ReversedPositionalChildren Successors(int vertex) => _successors.Successors(vertex);

    /// <inheritdoc/>
    public PositionalSlots SlotsOf(int vertex) => new(_graph, vertex);
}
