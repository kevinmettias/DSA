namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Any binary representation as a binary tree in its natural order (program S; the binary-tree-general arm): the
// topology a tree and the arity two, both the representation's own - it is reached only through a binary slots
// source - with the representation open. Its children are SlotTreeSuccessors' left-before-right view and its slots
// the source's. One generic struct covers every slots source, linked BinaryTreeNodes and the arena BinaryTreeForm
// among them, and SlotTreeAsRightToLeftBinaryTree binds the order of the same arm to right to left. The tree
// promise is the representation's, as SlotTreeSuccessors states (ARCHITECTURE.md §21.7): validated for a
// BinaryTreeForm's slots, construction-preserved for its arithmetic relatives, and the caller's
// precondition for BinaryTreeNode nodes, hand-wired or built by BinaryTreeForm.ToBinaryTreeNode.
/// <summary>A binary tree reached through any slots source, its children left before right.</summary>
/// <typeparam name="TVertex">The vertex type the source reaches.</typeparam>
/// <typeparam name="TSlots">A vertex's two slots.</typeparam>
/// <typeparam name="TSource">The representation's slots source.</typeparam>
/// <param name="source">The slots source.</param>
public readonly struct SlotTreeAsBinaryTree<TVertex, TSlots, TSource>(TSource source)
    : IBinaryTree<TVertex, ChildSlotsChildren<TVertex, TSlots>, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
{
    private readonly SlotTreeSuccessors<TVertex, TSlots, TSource> _tree = new(source);

    /// <inheritdoc/>
    public ChildSlotsChildren<TVertex, TSlots> Successors(TVertex vertex) => _tree.Successors(vertex);

    /// <inheritdoc/>
    public TSlots SlotsOf(TVertex vertex) => source.SlotsOf(vertex);
}
