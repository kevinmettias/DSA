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
/// <summary>A positional graph checked to be a binary tree, stating IRightToLeftBinaryTree over its general machinery.</summary>
public readonly struct PositionalGraphAsRightToLeftBinaryTree
    : IRightToLeftBinaryTree<int, ReversedPositionalChildren, PositionalSlots>
{
    private const string NotBinaryMessage = "A binary tree's vertices hold children only at positions 0 and 1.";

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
        Root = TreeShapeCheck.RootOf(graph.VertexCount, BinaryEdgesOf(graph));
        _graph = graph;
        _successors = new(graph);
    }

    /// <inheritdoc/>
    public ReversedPositionalChildren Successors(int vertex) => _successors.Successors(vertex);

    /// <inheritdoc/>
    public PositionalSlots SlotsOf(int vertex) => new(_graph, vertex);

    // The graph's edges, refused unless every one sits at position 0 or 1.
    private static IReadOnlyList<(int Parent, int Child)> BinaryEdgesOf(PositionalGraph graph)
    {
        var edges = new List<(int Parent, int Child)>();

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
            {
                if (graph.PositionOf(vertex, index) is not (BinaryChildSlot.Left or BinaryChildSlot.Right))
                {
                    throw new ArgumentException(NotBinaryMessage, nameof(graph));
                }

                edges.Add((vertex, graph.TargetOf(vertex, index)));
            }
        }

        return edges;
    }
}
