using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Positional;
using ReversedPositionalChildren = DSAExperimentation.DataStructures.Graphs.ReversedChildren<int, DSAExperimentation.DataStructures.Graphs.Positional.PositionalChildren>;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Positional;

// A positional DAG configured as a right-to-left binary tree (program S; the DAG-derived arm): the DAG's arity
// bound to two and its sharing ruled out - every vertex the child of at most one edge, exactly one root - with no
// reachability walk, because the DAG proved acyclicity when it was made, and an acyclic edge set with one
// parentless vertex and one parent for every other reaches all of them from it (TreeShapeCheck.RootOfAcyclic).
// Its order is bound to ReverseChildOrder over the DAG-tier witness, and its slots are read by position scan, as
// the graph-derived arm's are. Against that arm the logic removed is the cycle-and-reachability walk at
// configuration; the logic relied on instead is the DAG's own check when it was built. C# cannot make the DAG's
// witness implement IRightToLeftBinaryTree for these bindings alone, so this struct declares the contract and
// forwards, and the forwarding is part of the arm's cost (ARCHITECTURE 21.10).
// Realization (ARCHITECTURE.md §21.7): validated - the DAG validated acyclicity at construction, which lasts
// because the graph exposes no mutation, and this configuration validates arity and single parentage; both
// rely on the same upstream check rather than trusting the caller.
/// <summary>A positional DAG checked to be a binary tree, stating IRightToLeftBinaryTree over its general machinery.</summary>
public readonly struct PositionalDagAsRightToLeftBinaryTree
    : IRightToLeftBinaryTree<int, ReversedPositionalChildren, PositionalSlots>
{
    private readonly PositionalGraph _graph;
    private readonly PositionalDagSuccessors<ReverseChildOrder<int, PositionalChildren>, ReversedPositionalChildren> _successors;

    /// <summary>The vertex no edge reaches.</summary>
    public int Root { get; }

    /// <summary>Configures a positional DAG as a right-to-left binary tree, after checking its arity and that nothing is shared.</summary>
    /// <param name="dag">The DAG.</param>
    /// <exception cref="ArgumentException">A vertex has a child at a position other than 0 or 1, a vertex is reached twice, or more than one vertex is reached by none.</exception>
    public PositionalDagAsRightToLeftBinaryTree(PositionalDag dag)
    {
        ArgumentNullException.ThrowIfNull(dag);
        var edges = PositionalBinaryEdges.Of(dag.Graph, nameof(dag));
        Root = TreeShapeCheck.RootOfAcyclic(dag.Graph.VertexCount, edges);
        _graph = dag.Graph;
        _successors = new(dag);
    }

    /// <inheritdoc/>
    public ReversedPositionalChildren Successors(int vertex) => _successors.Successors(vertex);

    /// <inheritdoc/>
    public PositionalSlots SlotsOf(int vertex) => new(_graph, vertex);
}
