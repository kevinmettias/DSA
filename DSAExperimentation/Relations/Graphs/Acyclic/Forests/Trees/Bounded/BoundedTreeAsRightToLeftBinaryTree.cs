using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using ReversedBoundedChildren = DSAExperimentation.Relations.Graphs.ReversedChildren<int, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded.BoundedTreeChildren<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded.BinaryArity>>;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A bounded tree configured as a right-to-left binary tree (program S; the partially specialized arm): the
// arity bound to BinaryArity and the order to ReverseChildOrder, the tree's own position-scanning children
// view and the reversing view kept, so the configuration states the contract over the general bounded-tree
// machinery rather than replacing it. C# cannot make BoundedTreeSuccessors implement IRightToLeftBinaryTree
// for these type arguments alone, so this struct declares it and forwards; the forwarding is part of the arm's
// cost (ARCHITECTURE 21.10). Realization (ARCHITECTURE.md §21.7): validated through the wrapped BoundedTree,
// which validated the rooted-tree shape at construction and exposes no mutation.
/// <summary>A binary bounded tree whose children enumerate right to left, stating IRightToLeftBinaryTree.</summary>
/// <param name="tree">The binary bounded tree.</param>
public readonly struct BoundedTreeAsRightToLeftBinaryTree(BoundedTree<BinaryArity> tree)
    : IRightToLeftBinaryTree<int, ReversedBoundedChildren, BoundedTreeSlots>
{
    private readonly BoundedTreeAsRightToLeftTree<BinaryArity> _successors = new(tree);

    /// <inheritdoc/>
    public ReversedBoundedChildren Successors(int vertex) => _successors.Successors(vertex);

    /// <inheritdoc/>
    public BoundedTreeSlots SlotsOf(int vertex) => new(tree, vertex);
}
