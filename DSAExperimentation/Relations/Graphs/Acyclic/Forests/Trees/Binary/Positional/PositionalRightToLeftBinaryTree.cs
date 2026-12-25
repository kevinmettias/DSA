using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Positional;
using ReversedPositionalChildren = DSAExperimentation.DataStructures.Graphs.ReversedChildren<int, DSAExperimentation.DataStructures.Graphs.Positional.PositionalChildren>;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;

// The last step of the chain (Program Y, proof A): a sided binary tree read right child first. Every condition
// was established below it, so this step checks nothing at all - it binds an order, which is the only thing left
// to decide once the sides are named, and states the contract that order satisfies.
//
// PositionalDagAsRightToLeftBinaryTree reaches the same contract in one step, taking acyclicity from its DAG and
// checking arity, single parentage and the single root together; it stays as the partly specialized version, and
// the two agree on every tree. What this chain shows is that each condition can be added alone, and that a
// structure built from a parent uses the parent (N147) rather than restating what it promised.
/// <summary>A sided positional binary tree whose children are read right before left.</summary>
public readonly struct PositionalRightToLeftBinaryTree
    : IRightToLeftBinaryTree<int, ReversedPositionalChildren, PositionalSlots>
{
    private readonly PositionalGraph _graph;
    private readonly PositionalDagSuccessors<ReverseChildOrder<int, PositionalChildren>, ReversedPositionalChildren> _successors;

    /// <summary>Gets the sided binary tree this one binds an order to.</summary>
    public PositionalSidedBinaryTree Tree { get; }

    /// <summary>Gets the vertex no edge reaches, forwarded from the chain.</summary>
    public int Root => Tree.Root;

    /// <summary>Binds a sided binary tree's children to the right-to-left order.</summary>
    /// <param name="tree">The sided binary tree.</param>
    /// <exception cref="ArgumentNullException">The tree is null.</exception>
    public PositionalRightToLeftBinaryTree(PositionalSidedBinaryTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        Tree = tree;
        _graph = tree.Dag.Graph;
        _successors = new(tree.Dag);
    }

    /// <inheritdoc/>
    public ReversedPositionalChildren Successors(int vertex) => _successors.Successors(vertex);

    /// <inheritdoc/>
    public PositionalSlots SlotsOf(int vertex) => new(_graph, vertex);
}
