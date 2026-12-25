namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A bounded tree of any arity configured as a right-to-left tree (program S): the order bound to ReverseChildOrder,
// the arity left as the caller's witness, so a vertex's children enumerate from its last occupied position to its
// first. It is IRightToLeftTree without the binary contract - a right-to-left tree need not be binary - and the
// binary configuration, BoundedTreeAsRightToLeftBinaryTree, is this one at BinaryArity with the slots added.
// Realization (ARCHITECTURE.md §21.7): validated through the wrapped BoundedTree, which validated the rooted-tree
// shape at construction and exposes no mutation.
/// <summary>A bounded tree whose children enumerate right to left, stating IRightToLeftTree.</summary>
/// <typeparam name="TArity">The number of child positions per vertex.</typeparam>
/// <param name="tree">The bounded tree.</param>
public readonly struct BoundedTreeAsRightToLeftTree<TArity>(BoundedTree<TArity> tree)
    : IRightToLeftTree<int, ReversedChildren<int, BoundedTreeChildren<TArity>>>
    where TArity : struct, IArity
{
    private readonly BoundedTreeSuccessors<TArity, ReverseChildOrder<int, BoundedTreeChildren<TArity>>, ReversedChildren<int, BoundedTreeChildren<TArity>>> _successors = new(tree);

    /// <inheritdoc/>
    public ReversedChildren<int, BoundedTreeChildren<TArity>> Successors(int vertex) => _successors.Successors(vertex);
}
